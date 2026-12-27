using System;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// صنف مجرد (Abstract): ينفذ الخطوات المشتركة، وهي قراءة النص ومعالجة الأخطاء،
    /// ويترك تحليل النص للصنف الوارث.
    /// </summary>
    public abstract class RateFileReader : IRateReader
    {
        public DailyRates Read(string path)
        {
            string fileName = Path.GetFileName(path);
            try
            {
                string text = File.ReadAllText(path);
                return Parse(text);
            }
            catch (IOException ex)
            {
                throw new RateFileException(fileName + ": تعذرت قراءة الملف.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new RateFileException(fileName + ": لا توجد صلاحية لقراءة الملف.", ex);
            }
            catch (FormatException ex)
            {
                throw new RateFileException(fileName + ": " + ex.Message, ex);
            }
            catch (ArgumentException ex)
            {
                throw new RateFileException(fileName + ": " + ex.Message, ex);
            }
        }

        /// <summary>يحول النص إلى أسعار، ويرمي FormatException إذا كان التنسيق خاطئاً.</summary>
        protected abstract DailyRates Parse(string text);
    }
}
