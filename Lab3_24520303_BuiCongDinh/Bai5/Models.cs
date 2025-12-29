

using Newtonsoft.Json;

namespace Lab3_24520303_BuiCongDinh.Bai5
{
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Contributor { get; set; }
        public string Image { get; set; }
    }

    public class Message
    {
        public string Type { get; set; }
        public string Data { get; set; }
    }

    public static class JsonHelper
    {
        public static byte[] SerializeToBytes(object obj)
        {
            string json = JsonConvert.SerializeObject(obj);
            byte[] data = System.Text.Encoding.UTF8.GetBytes(json);

            // Thêm độ dài dữ liệu
            byte[] lengthBytes = BitConverter.GetBytes(data.Length);
            byte[] result = new byte[lengthBytes.Length + data.Length];

            Buffer.BlockCopy(lengthBytes, 0, result, 0, lengthBytes.Length);
            Buffer.BlockCopy(data, 0, result, lengthBytes.Length, data.Length);

            return result;
        }

        public static T DeserializeFromBytes<T>(byte[] data)
        {
            // Defensive: handle null or empty array
            if (data == null || data.Length == 0)
            {
                return default!;
            }

            string json = System.Text.Encoding.UTF8.GetString(data);

            if (string.IsNullOrWhiteSpace(json))
            {
                return default!;
            }

            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
