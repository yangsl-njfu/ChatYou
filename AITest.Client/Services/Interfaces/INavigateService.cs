using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.Services.Interfaces
{
    public interface INavigateService
    {
        object ListContent { get; set; }
        object DetailContent { get; set; }

        /// <summary>
        /// 切换到列表视图
        /// </summary>
        /// <param name="view"></param>
        void NavigateToList(string pageName);
    }
}
