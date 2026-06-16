using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace AITest.Client.Commands
{
    public class AsyncRelayCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            // 1. 检查是否正在执行
            if (_isExecuting)
                return false;
            
            // 2. 检查是否有自定义判断条件
            if (_canExecute == null)
                return true;  // 没有自定义条件，返回 true
            
            // 3. 执行自定义判断
            return _canExecute.Invoke();
        }

        public async void Execute(object? parameter)
        {
            _isExecuting = true;
            RaiseCanExecuteChanged();

            try
            {
                await _execute();
            }
            finally
            {
                _isExecuting = false;
                RaiseCanExecuteChanged();
            }
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
