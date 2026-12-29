namespace BE;

// đọc file .env (mỗi dòng dạng TEN=giá_trị) rồi đưa vào biến môi trường
public static class EnvFile
{
    public static void Load(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Chưa có file .env, hãy chép .env.example thành .env rồi sửa lại");
            return;
        }

        foreach (var line in File.ReadAllLines(path))
        {
            // bỏ dòng trống và dòng ghi chú
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;

            // chỉ tách ở dấu = đầu tiên vì giá trị cũng có thể chứa dấu =
            var parts = line.Split('=', 2);
            if (parts.Length == 2)
                Environment.SetEnvironmentVariable(parts[0].Trim(), parts[1].Trim());
        }
    }
}
