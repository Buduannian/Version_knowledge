using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
namespace JGVision
{
    public static class RegularExpression
    {
        /// <summary>
        /// 匹配多个数字
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string RegexDigit(string text)
        {
            return Regex.Match(text, @"[0-9]+").Value.Trim();
        }
        /// <summary>
        /// 匹配中文
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string RegexChinese(string text)
        {
            return Regex.Match(text, @"[\u4e00-\u9fa5]+").Value.Trim();
        }
        /// <summary>
        /// 匹配非中文
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string RegexNoChinese(string text)
        {
            return Regex.Match(text, @"[^\u4e00-\u9fa5]+").Value.Trim();
        }
        /// <summary>
        /// 匹配英文字母
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string RegexEnglishLetter(string text)
        {
            return Regex.Match(text, @"[a-zA-Z]+").Value.Trim();
        }
    }
}
