using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Renci.SshNet;
using Renci.SshNet.Sftp;



namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public class SftpHelper
    {
        private SftpClient _sftp;

        public bool Connected => _sftp.IsConnected;

        public SftpHelper(string ip, string port, string user, string pwd)
        {
            _sftp = new SftpClient(ip, int.Parse(port), user, pwd);
        }

        public bool Connect()
        {
            try
            {
                if (!Connected)
                {
                    _sftp.Connect();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"连接SFTP失败，原因：{ex.Message}");
            }
        }

        public void Disconnect()
        {
            try
            {
                if (_sftp != null && Connected)
                {
                    _sftp.Disconnect();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"断开SFTP失败，原因：{ex.Message}");
            }
        }

        public void Put(string localPath, string remotePath)
        {
            try
            {
                FileStream input = File.OpenRead(localPath);
                Connect();
                _sftp.UploadFile(input, remotePath);
                Disconnect();
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件上传失败，原因：{ex.Message}");
            }
        }

        public bool PutAllFiles(string localPath, string remotePath)
        {
            Connect();
            PutAll(localPath, remotePath);
            Disconnect();
            return true;
        }

        public void PutAll(string localPath, string remotePath)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(localPath);
            FileInfo[] files = directoryInfo.GetFiles();
            DirectoryInfo[] directories = directoryInfo.GetDirectories();
            if (files.Any())
            {
                FileInfo[] array = files;
                foreach (FileInfo fileInfo in array)
                {
                    FileStream input = File.OpenRead(fileInfo.FullName);
                    _sftp.UploadFile(input, remotePath + fileInfo.FullName.Replace(localPath, ""));
                }
            }
            if (!directories.Any())
            {
                return;
            }
            DirectoryInfo[] array2 = directories;
            foreach (DirectoryInfo directoryInfo2 in array2)
            {
                if (!_sftp.Exists(remotePath + directoryInfo2.FullName.Replace(localPath, "")))
                {
                    _sftp.CreateDirectory(remotePath + directoryInfo2.FullName.Replace(localPath, ""));
                    PutAll(directoryInfo2.FullName, remotePath + directoryInfo2.FullName.Replace(localPath, ""));
                }
            }
        }

        public bool CreateDirectory(string path, int type)
        {
            Connect();
            if (!_sftp.Exists(path))
            {
                if (type != 1)
                {
                    Disconnect();
                    return false;
                }
                _sftp.CreateDirectory(path);
                Disconnect();
            }
            return true;
        }

        public void Get(string remotePath, string localPath)
        {
            try
            {
                Connect();
                byte[] bytes = _sftp.ReadAllBytes(remotePath);
                Disconnect();
                File.WriteAllBytes(localPath, bytes);
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件获取失败，原因：{ex.Message}");
            }
        }

        public bool GetAllFiles(string remotePath, string localPath, Action<string> action)
        {
            Connect();
            GetAll(remotePath, localPath, action);
            Disconnect();
            return true;
        }

        public void GetAll(string remotePath, string localPath, Action<string> action)
        {
            // 原代码：
            // IEnumerable<SftpFile> enumerable = _sftp.ListDirectory(remotePath);

            // 修正后：
            IEnumerable<SftpFile> enumerable = _sftp.ListDirectory(remotePath).OfType<SftpFile>();

            SftpFile[] array = (enumerable as SftpFile[]) ?? enumerable.ToArray();
            if (enumerable == null || !array.Any())
            {
                return;
            }
            SftpFile[] array2 = array;
            foreach (SftpFile sftpFile in array2)
            {
                if (sftpFile.Name == "." || sftpFile.Name == "..")
                {
                    continue;
                }
                action(sftpFile.FullName);
                if (sftpFile.IsDirectory)
                {
                    if (!Directory.Exists(localPath + sftpFile.FullName.Replace(remotePath, "")))
                    {
                        Directory.CreateDirectory(localPath + sftpFile.FullName.Replace(remotePath, ""));
                    }
                    GetAll(sftpFile.FullName, localPath + sftpFile.FullName.Replace(remotePath, ""), action);
                }
                else
                {
                    byte[] bytes = _sftp.ReadAllBytes(sftpFile.FullName);
                    File.WriteAllBytes(localPath + sftpFile.FullName.Replace(remotePath, ""), bytes);
                }
            }
        }

        public void Delete(string remoteFile)
        {
            try
            {
                Connect();
                _sftp.Delete(remoteFile);
                Disconnect();
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件删除失败，原因：{ex.Message}");
            }
        }

        public void DeleteAll(string path)
        {
            foreach (SftpFile item in _sftp.ListDirectory(path))
            {
                if (!(item.Name == ".") && !(item.Name == ".."))
                {
                    if (!item.IsDirectory)
                    {
                        _sftp.DeleteFile(item.FullName);
                    }
                    else
                    {
                        DeleteAll(item.FullName);
                    }
                }
            }
            _sftp.DeleteDirectory(path);
        }

        public void DeleteFile(string remoteFile)
        {
            try
            {
                Connect();
                _sftp.DeleteFile(remoteFile);
                Disconnect();
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件删除失败，原因：{ex.Message}");
            }
        }

        public void DeleteDirectory(string path)
        {
            try
            {
                Connect();
                DeleteAll(path);
                Disconnect();
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件删除失败，原因：{ex.Message}");
            }
        }

        public bool ExistFolder(string path)
        {
            return _sftp.Exists(path);
        }

        public ArrayList GetFileList(string remotePath, string fileSuffix)
        {
            return GetFolderList(remotePath, fileSuffix, 2);
        }

        public List<string> GetFileNameList(string remotePath, string fileSuffix)
        {
            Connect();
            IEnumerable<SftpFile> source = (IEnumerable<SftpFile>)_sftp.ListDirectory(remotePath);
            Disconnect();
            return (from file in source
                    where file.Name.Length > 0 && !file.IsDirectory && file.Name != "." && file.Name != ".."
                    select file.Name).ToList();
        }

        public List<string> GetFolderNameList(string remotePath)
        {
            Connect();
            IEnumerable<SftpFile> source = (IEnumerable<SftpFile>)_sftp.ListDirectory(remotePath);
            Disconnect();
            return (from file in source
                    where file.Name.Length > 0 && file.IsDirectory && file.Name != "." && file.Name != ".."
                    select file.Name).ToList();
        }

        public DateTime GettFolderLastWriteTime(string remotePath)
        {
            return _sftp.GetLastWriteTime(remotePath);
        }

        public Dictionary<string, DateTime> GetFolderWriteTimeDict(string remotePath)
        {
            Connect();
            IEnumerable<SftpFile> source = (IEnumerable<SftpFile>)_sftp.ListDirectory(remotePath);
            Disconnect();
            return source.Where((SftpFile file) => file.IsDirectory && file.Name != "." && file.Name != ".." && file.Name.Length > 0).ToDictionary((SftpFile file) => file.Name, (SftpFile file) => file.LastWriteTime);
        }

        public Dictionary<string, DateTime> GetFileWriteTimeDict(string remotePath)
        {
            Connect();
            IEnumerable<SftpFile> source = (IEnumerable<SftpFile>)_sftp.ListDirectory(remotePath);
            Disconnect();
            return source.Where((SftpFile file) => !file.IsDirectory && file.Name != "." && file.Name != ".." && file.Name.Length > 0).ToDictionary((SftpFile file) => file.Name, (SftpFile file) => file.LastWriteTime);
        }

        public ArrayList GetFolderList(string remotePath, string fileSuffix, int type)
        {
            try
            {
                Connect();
                IEnumerable<SftpFile> enumerable = (IEnumerable<SftpFile>)_sftp.ListDirectory(remotePath);
                Disconnect();
                ArrayList arrayList = new ArrayList();
                foreach (SftpFile item in enumerable)
                {
                    string name = item.Name;
                    if (name == "." || name == "..")
                    {
                        continue;
                    }
                    switch (type)
                    {
                        case 0:
                            if (name.Length > 0 && fileSuffix == name.Substring(name.Length - fileSuffix.Length))
                            {
                                arrayList.Add(item.FullName);
                            }
                            break;
                        case 1:
                            if (item.IsDirectory && name.Length > 0 && fileSuffix == name.Substring(name.Length - fileSuffix.Length))
                            {
                                arrayList.Add(item.FullName);
                            }
                            break;
                        default:
                            if (!item.IsDirectory && name.Length > 0 && fileSuffix == name.Substring(name.Length - fileSuffix.Length))
                            {
                                arrayList.Add(item.FullName);
                            }
                            break;
                    }
                }
                return arrayList;
            }
            catch (Exception arg)
            {
                throw new Exception($"SFTP文件列表获取失败，原因：{arg}");
            }
        }

        public void Move(string oldRemotePath, string newRemotePath)
        {
            try
            {
                Connect();
                _sftp.RenameFile(oldRemotePath, newRemotePath);
                Disconnect();
            }
            catch (Exception ex)
            {
                throw new Exception($"SFTP文件移动失败，原因：{ex.Message}");
            }
        }

        public bool PutFileByByte(string remotePath, byte[] bytes)
        {
            Connect();
            _sftp.WriteAllBytes(remotePath, bytes);
            Disconnect();
            return true;
        }

        public byte[] GetFileByByte(string remotePath)
        {
            Connect();
            byte[] result = _sftp.ReadAllBytes(remotePath);
            Disconnect();
            return result;
        }
    }
}


