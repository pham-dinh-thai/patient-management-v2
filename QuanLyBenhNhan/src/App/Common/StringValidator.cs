using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyBenhNhan.App.Common
{
    internal class StringValidator
    {
        public static void NotNullOrEmpty(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new ArgumentException("Trường này không được bỏ trống");
            }
        }

        public static void MaxLength(string input, int maxLength)
        {
            if (input.Length > maxLength)
            {
                throw new ArgumentException($"Độ dài ký tự tối đa là {maxLength} ký tự");
            }
        }

        public static void MinLength(string input, int minLength)
        {
            if (input.Length < minLength)
            {
                throw new ArgumentException($"Độ dài ký tự tối thiểu là {minLength} ký tự");
            }
        }

    }
}
