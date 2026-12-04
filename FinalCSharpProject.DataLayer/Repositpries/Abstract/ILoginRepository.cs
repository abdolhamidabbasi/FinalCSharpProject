using System;
using System.Collections.Generic;
using System.Text;

namespace FinalCSharpProject.DataLayer.Repositpries.Abstract
{
    internal interface ILoginRepository
    {
        /// <summary>
        /// قرارداد خواندن اطلاعات ورود (نام کاربری و رمزعبور) از دیتاسورس.
        /// خروجی یک Dictionary از "نام کاربری" به "رمزعبور" است.
        /// </summary>
            Dictionary<string, string> GetLogins();
    }
}
