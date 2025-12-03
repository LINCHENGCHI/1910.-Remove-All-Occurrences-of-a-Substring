using System;
using System.Text; // 必須加上這行，才能使用 StringBuilder

namespace _1910._Remove_All_Occurrences_of_a_Substring
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入字串 s：");
            string s = Console.ReadLine();

            Console.Write("請輸入字串 part：");
            string part = Console.ReadLine();

            string result = RemoveOccurrences(s, part);

            Console.WriteLine("移除後結果：" + result);
        }

        public static string RemoveOccurrences(string s, string part)
        {
            int partLen = part.Length;
            var sb = new StringBuilder();

            foreach (char c in s)
            {
                sb.Append(c);

                // 檢查最後 partLen 個字是否等於 part
                if (sb.Length >= partLen &&
                    sb.ToString(sb.Length - partLen, partLen) == part)
                {
                    sb.Remove(sb.Length - partLen, partLen);
                }
            }

            return sb.ToString();
        }
    }
}

/*
public class Solution
{
    public string RemoveOccurrences(string s, string part)
    {
        while (s.Contains(part))
        {
            int index = s.IndexOf(part);
            s = s.Remove(index, part.Length);
        }

        return s;
    }
}

*/
