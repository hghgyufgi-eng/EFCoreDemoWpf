using EFCoreDemoWpf.ViewModels;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace EFCoreDemoWpf
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void ButtonLoadAnimation_Completed(object sender, EventArgs e)
        {
            // 动画完成后的处理，可以在这里添加额外的效果
        }

        // 限制页码输入只能是数字
        private void CurrentPageTextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            // 只允许输入数字
            e.Handled = !IsTextAllowed(e.Text);
        }

        // 检查输入是否为数字
        private static bool IsTextAllowed(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        // 处理页码输入完成或失去焦点时的验证
        private void CurrentPageTextBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                ValidateCurrentPageInput(sender as TextBox);
                // 失去焦点以更新绑定
                (sender as TextBox)?.MoveFocus(new System.Windows.Input.TraversalRequest(System.Windows.Input.FocusNavigationDirection.Next));
            }
        }

        // 验证页码输入并自动调整
        private void ValidateCurrentPageInput(TextBox textBox)
        {
            if (textBox == null)
                return;
            
            // 将DataContext转换为MainViewModel并检查
            var vm = DataContext as MainViewModel;
            if (vm == null)
                return;

            if (string.IsNullOrEmpty(textBox.Text))
            {
                vm.CurrentPage = 1;
                return;
            }

            if (int.TryParse(textBox.Text, out int pageNumber))
            {
                // 确保页码在有效范围内
                if (pageNumber < 1)
                    vm.CurrentPage = 1;
                else if (pageNumber > vm.TotalPages)
                    vm.CurrentPage = vm.TotalPages;
                // 如果页码有效，则不需要修改
            }
            else
            {
                // 如果输入不是数字，则重置为当前页
                vm.CurrentPage = vm.CurrentPage;
            }
        }

        //// 背景视频在MainWindow.xaml.cs中添加
        //// 监听BackgroundVideo的Loaded事件，加载视频文件并播放
        //private void BackgroundVideo_Loaded(object sender, RoutedEventArgs e)
        //{
        //    // 尝试多种路径
        //    string[] pathsToTry = new string[]
        //    {
        //System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "naturevudeo.mp4"),
        //System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "assets", "naturevudeo.mp4"),
        //"assets/naturevudeo.mp4"
        //    };

        //    foreach (var path in pathsToTry)
        //    {
        //        if (System.IO.File.Exists(path))
        //        {
        //            BackgroundVideo.Source = new Uri(path, UriKind.RelativeOrAbsolute);
        //            BackgroundVideo.Play();
        //            return;
        //        }
        //    }

        //    if (DataContext is MainViewModel vm){
        //        vm.ErrorMessage = "所有路径都未找到视频文件，请检查文件属性和路径";
        //    }
        //}

        //private void BackgroundVideo_MediaEnded(object sender, RoutedEventArgs e)
        //{
        //    BackgroundVideo.Position = TimeSpan.Zero;
        //    BackgroundVideo.Play();
        //}

        //private void BackgroundVideo_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        //{
        //    if (DataContext is MainViewModel vm){
        //        vm.ErrorMessage = $"视频播放失败: {e.ErrorException?.Message}";
        //    }
        //}
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 初始化密码框绑定
            if (DataContext is MainViewModel vm)
            {
                // 绑定PasswordBox到ViewModel
                vm.PasswordBox = this.PasswordBox;

                // 设置初始密码（如果有选中项）
                if (vm.SelectedItem != null)
                {
                    PasswordBox.Password = vm.SelectedItem.Pasword ?? "";
                }

                // 监听选中项变化和错误状态变化
                vm.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(MainViewModel.SelectedItem) && vm.SelectedItem != null)
                    {
                        PasswordBox.Password = vm.SelectedItem.Pasword ?? "";
                    }
                    // 监听HasError变化来控制错误提示的显示和隐藏
                    else if (args.PropertyName == nameof(MainViewModel.HasError))
                    {
                        if (vm.HasError)
                        {
                            // 显示错误提示动画
                            ShowErrorAnimation();
                        }
                        else
                        {
                            // 隐藏错误提示动画
                            HideErrorAnimation();
                        }
                    }
                };
            }
        }
      
      

        // 显示错误动画
        private void ShowErrorAnimation()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    Storyboard showError = (Storyboard)FindResource("ErrorShowAnimation");
                    //if (showError != null)
                    //{
                    //    // 确保Border可见
                    //    ErrorBorder.Visibility = Visibility.Visible;
                    //    showError.Begin(ErrorBorder);
                    //}
                    //else
                    //{
                        
                    //}
                    // 备用方案：直接显示
                    ErrorBorder.Visibility = Visibility.Visible;
                    ErrorBorder.Opacity = 1;
                    ErrorBorder.Margin = new Thickness(10, 10, 10, 0);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("ShowErrorAnimation failed: " + ex.Message);
                Debug.WriteLine($"Error: {ex}");
            }
        }

        // 隐藏错误动画
        private void HideErrorAnimation()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    Storyboard hideError = (Storyboard)FindResource("ErrorHideAnimation");
                    if (hideError != null)
                    {
                        hideError.Begin(ErrorBorder);

                        // 动画完成后隐藏Border
                        hideError.Completed += (s, e) =>
                        {
                            ErrorBorder.Visibility = Visibility.Collapsed;
                        };
                    }
                    else
                    {
                        // 备用方案：直接隐藏
                        ErrorBorder.Visibility = Visibility.Collapsed;
                        ErrorBorder.Opacity = 0;
                        ErrorBorder.Margin = new Thickness(10, -50, 10, 0);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("HideErrorAnimation failed: " + ex.Message);
                Debug.WriteLine($"Error: {ex}");
           
            }

            // 密码变更时更新ViewModel
            PasswordBox.PasswordChanged += (s, args) =>
            {
                if (DataContext is MainViewModel viewModel &&
                    viewModel.SelectedItem != null)
                {
                    viewModel.SelectedItem.Pasword = PasswordBox.Password;
                }
            };
        }
    }

}