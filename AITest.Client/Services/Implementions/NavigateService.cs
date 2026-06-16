using AITest.Client.Services.Interfaces;
using AITest.Client.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AITest.Client.Services.Implementions
{
    public class NavigateService : INavigateService
    {
        private readonly IServiceProvider _sp;

        public object ListContent { get; set; }
        public object DetailContent { get; set; }

        public NavigateService(IServiceProvider sp)
        {
            _sp = sp;
        }

        /// <summary>
        /// 切换列表页面
        /// </summary>
        /// <param name="pageName"></param>
        public void NavigateToList(string pageName)
        {
            switch (pageName)
            {
                case "消息":
                    var listVm = _sp.GetRequiredService<ListContentViewModel>();
                    var detailVm = _sp.GetRequiredService<DetailContentViewModel>();
                    listVm.SetDetailViewModel(detailVm);

                    ListContent = listVm;
                    DetailContent = detailVm;
                    break;
                case "联系人":
                    ListContent = _sp.GetRequiredService<ListContentViewModel>();
                    DetailContent = _sp.GetRequiredService<DetailContentViewModel>();
                    break;
            }
        }
    }
}
