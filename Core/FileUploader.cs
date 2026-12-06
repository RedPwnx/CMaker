using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace CMaker5.Core
{
    class FileUploader
    {

        private static string GenerateRandomString(int length = 5)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }
            return new string(result);
        }

        public static async Task<string> UploadFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new ArgumentException("Files to upload cannot be empty.");
            }

            byte[] fileRaw = File.ReadAllBytes(filePath);
            return await UploadByteArrayAsync(fileRaw);
        }

        public static async Task<string> UploadTextAsync(string textToUpload)
        {
            if (string.IsNullOrEmpty(textToUpload))
                throw new ArgumentException("Text to upload cannot be empty.");

            byte[] fileRaw = Encoding.UTF8.GetBytes(textToUpload);
            return await UploadByteArrayAsync(fileRaw);
        }

        private static async Task<string> UploadByteArrayAsync(byte[] fileRaw)
        {
            HttpClient HttpClient = new HttpClient();
            MultipartFormDataContent HttpContent = new MultipartFormDataContent();
            string randomString = GenerateRandomString();
            HttpContent.Add(new StringContent("fileupload"), "reqtype");
            HttpContent.Add(new StringContent(""), "userhash");
            HttpContent.Add(new ByteArrayContent(fileRaw), "fileToUpload", $"{randomString}");

            try
            {
                HttpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
                HttpResponseMessage response = await HttpClient.PostAsync("https://catbox.moe/user/api.php", HttpContent);
                if (!response.IsSuccessStatusCode)
                {
                    Debug.WriteLine($"Something went wrong\nStatus Code: {response.StatusCode} - Message: {response.Content.ReadAsStringAsync()}");
                    return null;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Http Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return null;
            }
            return null;
        }
    }

}