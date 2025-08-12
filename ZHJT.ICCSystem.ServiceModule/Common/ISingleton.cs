
namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public class ISingleton<T> where T : ISingleton<T>, new()
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new T();
                }
                return _instance;
            }
        }
    }
}
