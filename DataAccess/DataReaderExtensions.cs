using System.Data;

namespace BRGateway24.DataAccess
{
    public static  class DataReaderExtensions
    {
        public static T ConvertToObject<T>(this IDataRecord reader) where T : new()
        {
            T obj = new T();

            var properties = typeof(T).GetProperties();

            foreach (var prop in properties)
            {
                    if (!prop.CanWrite)
                        continue;

                try
                {
                    int ordinal = reader.GetOrdinal(prop.Name);

                    if (!reader.IsDBNull(ordinal))
                    {
                        var value = reader.GetValue(ordinal);
                        prop.SetValue(obj, Convert.ChangeType(value, prop.PropertyType));
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    // Column doesn't exist, ignore it.
                }
            }

            return obj;
        }
    }
}
