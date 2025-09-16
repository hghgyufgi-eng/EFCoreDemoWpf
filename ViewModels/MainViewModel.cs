using CommunityToolkit.Mvvm.Input;
using EFCoreDemoWpf.Models;
using EFCoreDemoWpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static EFCoreDemoWpf.Services.ApiService;

namespace EFCoreDemoWpf.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService = new ApiService();
        //ObservableCollection 是 WPF 中常用的集合类型，它实现了 INotifyCollectionChanged 接口，当集合中的元素添加、删除或修改时，会自动通知 UI 进行更新
        private ObservableCollection<Demo1> _demoItems = new ObservableCollection<Demo1>();
        private Demo1 _selectedItem;
        private Demo1 _editItem; // 用于编辑的临时对象
        private Demo1 _inputItem; // 用于输入框绑定的对象
        private bool _isDialogOpen;
        private bool _showPasswordField;
        private string _dialogTitle;
        private string _errorMessage;
        private bool _hasError;
        private int _currentSearchId;

        //密码输入框属性
        public PasswordBox PasswordBox { get; set; }

        public ObservableCollection<Demo1> DemoItems
        {
            get => _demoItems;
            set
            {
                _demoItems = value;
                OnPropertyChanged();
            }
        }

        public Demo1 SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
            }
        }

        public Demo1 InputItem
        {
            get => _inputItem;
            set
            {
                _inputItem = value;
                OnPropertyChanged(nameof(InputItem));
            }
        }

        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set
            {
                _isDialogOpen = value;
                OnPropertyChanged();
            }
        }

        public bool ShowPasswordField
        {
            get => _showPasswordField;
            set
            {
                _showPasswordField = value;
                OnPropertyChanged();
            }
        }

        public string DialogTitle
        {
            get => _dialogTitle;
            set
            {
                _dialogTitle = value;
                OnPropertyChanged();
            }
        }

        public bool HasError
        {
            get => _hasError;
            set
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                HasError = !string.IsNullOrEmpty(value);
            }
        }

        // 分页相关属性
        private List<Demo1> _allDemoItems; // 存储所有数据
        private int _currentPage = 1;
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                if (_currentPage != value)
                {
                    _currentPage = value;
                    OnPropertyChanged();
                    UpdatePagedItems();
                }
            }
        }

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set
            {
                if (_pageSize != value && value > 0)
                {
                    _pageSize = value;
                    OnPropertyChanged();
                    CurrentPage = 1; // 重置到第一页
                    
                    // 显式调用UpdatePagedItems确保数据更新
                    UpdatePagedItems();
                }
            }
        }

        public int TotalPages => _allDemoItems != null ? (int)Math.Ceiling((double)_allDemoItems.Count / PageSize) : 0;
        public int TotalItems => _allDemoItems?.Count ?? 0;
        public int StartItemIndex => (_allDemoItems != null && _allDemoItems.Count > 0) ? ((CurrentPage - 1) * PageSize + 1) : 0;
        public int EndItemIndex => Math.Min(CurrentPage * PageSize, TotalItems);

        // 分页命令
        public ICommand FirstPageCommand { get; }
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand LastPageCommand { get; }
        public ICommand PageSizeChangedCommand { get; }


        public ICommand LoadDataCommand { get; }
        public ICommand ShowAddDialogCommand { get; }
        public ICommand ShowEditDialogCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand ConfirmDialogCommand { get; }
        public ICommand CancelDialogCommand { get; }
        public ICommand ClearErrorCommand { get; }//动画取消命令
        public ICommand SearchByIdCommand { get; }
        
        private int _searchId;
        public int SearchId
        {
            get => _searchId;
            set
          {
                _searchId = value;
                OnPropertyChanged();
            }
        }
      

        public MainViewModel()
        {
            LoadDataCommand = new RelayCommand(async () => await LoadData());
            ShowAddDialogCommand = new RelayCommand(ShowAddDialog);
            ShowEditDialogCommand = new RelayCommand(ShowEditDialog);
            DeleteItemCommand = new RelayCommand(async () => await DeleteItem());
            ConfirmDialogCommand = new RelayCommand(async () => await ConfirmDialog());
            CancelDialogCommand = new RelayCommand(CancelDialog);
            ClearErrorCommand = new RelayCommand(ClearError);
            SearchByIdCommand = new RelayCommand(async () => await SearchById());
            
            // 分页命令初始化
            FirstPageCommand = new RelayCommand(GoToFirstPage);
            PreviousPageCommand = new RelayCommand(GoToPreviousPage);
            NextPageCommand = new RelayCommand(GoToNextPage);
            LastPageCommand = new RelayCommand(GoToLastPage);
            PageSizeChangedCommand = new RelayCommand<object>(ChangePageSize);
            
            // 页面加载时自动执行查询
            Task.Run(async () => await LoadData());
        }

        // 分页方法实现
        private void GoToFirstPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage = 1;
            }
        }

        private void GoToPreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
            }
        }

        private void GoToNextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
            }
        }

        private void GoToLastPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage = TotalPages;
            }
        }
        // 改变分页大小
        private void ChangePageSize(object parameter)
        {
            if (int.TryParse(parameter?.ToString(), out int newPageSize) && newPageSize > 0)
            {
                PageSize = newPageSize;
            }
        }

        // 更新分页数据
        private void UpdatePagedItems()
        {
            if (_allDemoItems == null || _allDemoItems.Count == 0)
            {
                DemoItems = new ObservableCollection<Demo1>();
                return;
            }

            var pagedItems = _allDemoItems
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            DemoItems = new ObservableCollection<Demo1>(pagedItems);
            
            // 通知UI更新分页相关的计算属性
            OnPropertyChanged(nameof(TotalPages));
            OnPropertyChanged(nameof(TotalItems));
            OnPropertyChanged(nameof(StartItemIndex));
            OnPropertyChanged(nameof(EndItemIndex));
        }

        private async Task LoadData()
        {
            try
            {
                ErrorMessage = string.Empty;
                var items = await _apiService.GetDemo1();
                
                // 保存所有数据用于分页
                _allDemoItems = items.ToList();
                
                // 重置到第一页并更新分页数据
                CurrentPage = 1;
                
                // 显式调用UpdatePagedItems确保数据更新
                UpdatePagedItems();
            }
            catch (ApiException ex)
            {
                ErrorMessage = $"加载数据失败: {ex.Message}";
                MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"发生未知错误: {ex.Message}";
            }
        }
        
        // 根据ID查询数据
        private async Task SearchById()
        {
            try
            {
                ErrorMessage = string.Empty;
                
                // 保存当前SearchId值
                _currentSearchId = SearchId;
                
                // 立即重置搜索框的值，避免下次搜索时使用旧值
                SearchId = 0;
                
                // 注意：int类型不能为null，但WPF数据绑定在处理空值时可能会有未预期的行为
                if (_currentSearchId <= 0)
                {
                    MessageBox.Show("请输入有效的正整数ID", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // 调用ApiService按ID查询
                var result = await _apiService.GetDemo1ByIdAsync(_currentSearchId);
                
                // 将Demo4Dto转换为Demo1
                var demoItem = new Demo1
                {
                    Id = result.Id,
                    Name = result.Name,
                    Age = result.Age,
                    Email = result.Email,
                    CreateAt = result.CreateAt
                };
                
                // 设置为搜索结果列表，以便分页控件正常显示
                _allDemoItems = new List<Demo1> { demoItem };
                CurrentPage = 1; // 重置到第一页
                
                // 显式调用UpdatePagedItems确保数据更新
                UpdatePagedItems();
                
                // 自动选中查询结果
                // 注意：需要在UpdatePagedItems之后设置SelectedItem
                await Task.Delay(50).ContinueWith(_ =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (DemoItems != null && DemoItems.Count > 0)
                        {
                            SelectedItem = DemoItems.First();
                        }
                    });
                });
            }
            catch (HttpRequestException ex)
            {
                // 处理HTTP异常，通常是当ID不存在时返回的404错误
                if (ex.Message.Contains("500"))
                {
                    ErrorMessage = $"ID为{_currentSearchId}的数据不存在";
                    MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    ErrorMessage = $"数据请求失败: {ex.Message}";
                    
                }
                // 重新加载所有数据，以便用户可以看到完整列表
                await LoadData();
            }
            catch (ApiException ex)
            {
                // ApiService已经处理了错误信息的提取和格式化
                ErrorMessage = $"查询数据失败: {ex.Message}";
                MessageBox.Show($"网络请求失败：{ex.Message}");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"发生未知错误: {ex.Message}";
            }
           
        }

        private void ShowAddDialog()// 添加新记录
        {
            ErrorMessage = string.Empty;
            _editItem = new Demo1();
            InputItem = _editItem; // 输入框绑定到InputItem
            DialogTitle = "添加新记录";
            ShowPasswordField = true;
            if (PasswordBox != null)
            {
                PasswordBox.Password = "";
            }
            IsDialogOpen = true;
        }

        private void ShowEditDialog()// 编辑记录
        {
            ErrorMessage = string.Empty;
            if (SelectedItem == null)
            {
                ErrorMessage = "请先选择一条记录";
                MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 创建选中项的深拷贝用于编辑:创建原始对象的完整副本（包括对象内部的所有数据），然后对这个副本进行修改，而不是直接修改原始对象。
            _editItem = new Demo1
            {
                Id = SelectedItem.Id,
                Name = SelectedItem.Name,
                Age = SelectedItem.Age,
                Email = SelectedItem.Email,
                CreateAt = SelectedItem.CreateAt,
                Pasword = SelectedItem.Pasword
            };

            InputItem = _editItem; // 输入框绑定到InputItem
            DialogTitle = "编辑记录";
            ShowPasswordField = false;
            IsDialogOpen = true;
        }

        private async Task ConfirmDialog()//提交对话框
        {
            try
            {
                ErrorMessage = string.Empty;
                if (ShowPasswordField) // 添加操作
                {
                    await AddItem();
                    IsDialogOpen = false; // 只有成功时才关闭对话框
                }
                else // 编辑操作
                {
                    await UpdateItem();
                    IsDialogOpen = false; // 只有成功时才关闭对话框
                }
            }
            catch (ApiException ex)
            {
                ErrorMessage = ex.Message;
                MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"操作失败: {ex.Message}";
            }
            
          
        }

        private void CancelDialog()// 取消对话框
        {
            ErrorMessage = string.Empty;
            IsDialogOpen = false;
        }
        private async Task AddItem()// 添加新记录,调用apiService
        {
            // 移除前端验证，完全依赖后端验证
            // 只需确保对象不为null
            if (_editItem == null)
            {
                throw new ApiException("添加对象不能为空", "Validation Error", 400);
            }

            if (string.IsNullOrWhiteSpace(PasswordBox?.Password))
            {
                throw new ApiException("密码是必填字段", "Validation Error", 400);
            }

            var newItem = new Demo1Dto
            {
                Name = _editItem.Name,
                Pasword = PasswordBox?.Password ?? "defaultPassword",
                Age = _editItem.Age,
                Email = _editItem.Email,
                CreateAt = DateTime.Now
            };

            var addedItem = await _apiService.PostDemo1Async(newItem);
            DemoItems.Add(addedItem);
            SelectedItem = addedItem;
        }

        private async Task UpdateItem()// 更新记录,调用apiService
        {
            // 移除前端验证，完全依赖后端验证
            // 只需确保对象不为null
            if (_editItem == null)
            {
                MessageBox.Show("编辑对象不能为空", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            var itemToUpdate = new Demo3Dto
            {
                Id = _editItem.Id,
                Name = _editItem.Name,
                Age = _editItem.Age,
                Email = _editItem.Email,
                CreateAt = _editItem.CreateAt
            };

            var updatedItem = await _apiService.UpdateDemo1Async(itemToUpdate);

            // 更新列表项
            var originalItem = DemoItems.FirstOrDefault(item => item.Id == updatedItem.Id);
            if (originalItem != null)
            {
                var index = DemoItems.IndexOf(originalItem);
                DemoItems[index] = new Demo1
                {
                    Id = updatedItem.Id,
                    Name = updatedItem.Name,
                    Age = updatedItem.Age,
                    Email = updatedItem.Email,
                    CreateAt = updatedItem.CreateAt,
                    Pasword = originalItem.Pasword
                };
                SelectedItem = DemoItems[index];
            }
        }

        private async Task DeleteItem()
        {
            try
            {
                ErrorMessage = string.Empty;
                if (SelectedItem == null)
                {
                    ErrorMessage = "请先选择一条记录";
                    return;
                }

                if (MessageBox.Show("确定要删除这条记录吗?", "确认删除", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    await _apiService.DeleteDemo1Async(SelectedItem.Id);
                    DemoItems.Remove(SelectedItem);
                    SelectedItem = null;
                }
            }
            catch (ApiException ex)
            {
                ErrorMessage = $"删除失败: {ex.Message}";
                MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"删除失败: {ex.Message}";
            }
            MessageBox.Show(ErrorMessage, "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }

}