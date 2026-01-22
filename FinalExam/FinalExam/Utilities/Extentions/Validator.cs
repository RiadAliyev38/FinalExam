using FinalExam.Utilities.Enums;

namespace FinalExam.Utilities.Extentions
{
    public static class Validator
    {
        public static bool ValidatorType(this IFormFile formFile, string type)
        {
            if (formFile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }
        
        public static bool ValidatorSize(this IFormFile formFile, FileSize fileSize , int size)
        {
            switch (fileSize)
            {
                case FileSize.KB:
                    return formFile.Length > size * 1024;
                case FileSize.MB:
                    return formFile.Length > size * 1024*1024;
                case FileSize.GB:
                    return formFile.Length > size * 1024*1024*1024;
            }
            return false;
        }

        public async static Task<string> CreateFile(this IFormFile formFile,params string[] roots)
        {
            string fileName=string.Concat(Guid.NewGuid().ToString(),formFile.FileName);
            string path = String.Empty;
            for(int i=0; i<roots.Length; i++)
            {
                path=Path.Combine(path,roots[i]);
            }
            path = Path.Combine(path,fileName);

            using(FileStream fileStream = new(path, FileMode.Create))
            {
                await formFile.CopyToAsync(fileStream);
            }
            return fileName;
        }


        public static void DeleteFile(this string fileName, params string[] roots)
        {
            string path = String.Empty;
            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, fileName);

            File.Delete(path);
        }
    }
}
