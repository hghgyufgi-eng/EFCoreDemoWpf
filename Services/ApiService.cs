using EFCoreDemoWpf.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;

namespace EFCoreDemoWpf.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient; // 注入 HttpClient 实例
        private const string BaseUrl = "https://localhost:7223/api/Demo1/";// 定义 API 地址

        public ApiService()// 构造函数注入 HttpClient 实例
        {
            _httpClient = new HttpClient();// 实例化 HttpClient 实例
            // 确保日志目录存在
            EnsureLogDirectoryExists();
        }

        // 确保日志目录存在
        private void EnsureLogDirectoryExists()
        {
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Debug");//拼合路径
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
        }

        // 记录API请求日志
        private async Task LogApiRequestAsync(string method, string url, string requestBody = null, HttpResponseMessage response = null, string errorMessage = null)
        {
            try
            {
                string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Debug");
                string logFilePath = Path.Combine(logDirectory, $"ApiLog_{DateTime.Now:yyyy-MM-dd}.txt");//设置数据
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

                StringBuilder logBuilder = new StringBuilder();
                logBuilder.AppendLine($"[{timestamp}] [{method}] {url}");
                
                if (!string.IsNullOrEmpty(requestBody))
                {
                    logBuilder.AppendLine($"Request Body: {requestBody}");
                }
                
                if (response != null)
                {
                    logBuilder.AppendLine($"Response Status Code: {(int)response.StatusCode} ({response.StatusCode})");
                }
                
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    logBuilder.AppendLine($"Error: {errorMessage}");
                }
                
                logBuilder.AppendLine(new string('-', 80));

                // 异步写入日志文件
                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    await writer.WriteAsync(logBuilder.ToString());
                }
            }
            catch (Exception ex)
            {
                // 如果日志记录失败，不影响主功能
                Debug.WriteLine($"Failed to write log: {ex.Message}");
            }
        }

        public async Task<List<Demo1>> GetDemo1()// 异步获取 Demo1 数据
        {
            string url = BaseUrl + "GetDemo1";
            // 记录请求开始
            await LogApiRequestAsync("GET", url);
            
            try
            {
                var response = await _httpClient.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await ExtractErrorMessage(response, responseContent);
                    // 记录错误响应
                    await LogApiRequestAsync("GET", url, null, response, errorMessage);
                    throw new ApiException(errorMessage, response.StatusCode.ToString(), (int)response.StatusCode);
                }
                
                // 记录成功响应
                await LogApiRequestAsync("GET", url, null, response);
                return await response.Content.ReadAsAsync<List<Demo1>>();
            }
            catch (Exception ex)
            {
                // 记录未捕获的异常
                if (!(ex is ApiException))
                {
                    await LogApiRequestAsync("GET", url, null, null, ex.Message);
                }
                throw;
            }
        }

        //根据id获取Demo1数据
        public async Task<Demo4Dto> GetDemo1ByIdAsync(int id)
        {
            string url = $"{BaseUrl}GetDemo1ById?id={id}";
            // 记录请求开始
            await LogApiRequestAsync("GET", url);
            
            try
            {
                var response = await _httpClient.GetAsync(url);
                
                // 读取响应内容用于错误处理
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await ExtractErrorMessage(response, responseContent);
                    // 记录错误响应
                    await LogApiRequestAsync("GET", url, null, response, errorMessage);
                    throw new ApiException(errorMessage, response.StatusCode.ToString(), (int)response.StatusCode);
                }
                
                // 记录成功响应
                await LogApiRequestAsync("GET", url, null, response);
                return await response.Content.ReadAsAsync<Demo4Dto>();
            }
            catch (Exception ex)
            {
                // 记录未捕获的异常
                if (!(ex is ApiException))
                {
                    await LogApiRequestAsync("GET", url, null, null, ex.Message);
                }
                throw;
            }
        }

        public async Task<Demo1> PostDemo1Async(Demo1Dto demo1Dto)
        {
            string url = $"{BaseUrl}PostDemo1";
            string requestBody = JsonConvert.SerializeObject(demo1Dto);
            // 记录请求开始
            await LogApiRequestAsync("POST", url, requestBody);
            
            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, demo1Dto);

                // 读取响应内容用于错误处理
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await ExtractErrorMessage(response, responseContent);
                    // 记录错误响应
                    await LogApiRequestAsync("POST", url, requestBody, response, errorMessage);
                    throw new ApiException(errorMessage, response.StatusCode.ToString(), (int)response.StatusCode);
                }
                
                // 记录成功响应
                await LogApiRequestAsync("POST", url, requestBody, response);
                string responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Demo1>(responseJson);
            }
            catch (Exception ex)
            {
                // 记录未捕获的异常
                if (!(ex is ApiException))
                {
                    await LogApiRequestAsync("POST", url, requestBody, null, ex.Message);
                }
                throw;
            }
        }

        public async Task<Demo3Dto> UpdateDemo1Async(Demo3Dto demo3Dto)
        {
            string url = $"{BaseUrl}UpdateDemo1";
            string requestBody = JsonConvert.SerializeObject(demo3Dto);
            // 记录请求开始
            await LogApiRequestAsync("PUT", url, requestBody);
            
            try
            {
                var response = await _httpClient.PutAsJsonAsync(url, demo3Dto);

                // 读取响应内容用于错误处理
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await ExtractErrorMessage(response, responseContent);
                    //MessageBox.Show(errorMessage);
                    // 记录错误响应
                    await LogApiRequestAsync("PUT", url, requestBody, response, errorMessage);
                    throw new ApiException(errorMessage, response.StatusCode.ToString(), (int)response.StatusCode);//捕获异常并且抛出错误信息
                }
                
                // 记录成功响应
                await LogApiRequestAsync("PUT", url, requestBody, response);
                return await response.Content.ReadAsAsync<Demo3Dto>();
            }
            catch (Exception ex)
            {
                // 记录未捕获的异常
                if (!(ex is ApiException))
                {
                    await LogApiRequestAsync("PUT", url, requestBody, null, ex.Message);
                }
                throw;
            }
        }

        public async Task<Demo1> DeleteDemo1Async(int id)
        {
            string url = $"{BaseUrl}DeleteDemo1/{id}";
            // 记录请求开始
            await LogApiRequestAsync("DELETE", url);
            
            try
            {
                var response = await _httpClient.DeleteAsync(url);

                // 读取响应内容用于错误处理
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = await ExtractErrorMessage(response, responseContent);
                    // 记录错误响应
                    await LogApiRequestAsync("DELETE", url, null, response, errorMessage);
                    throw new ApiException(errorMessage, response.StatusCode.ToString(), (int)response.StatusCode);
                }
                
                // 记录成功响应
                await LogApiRequestAsync("DELETE", url, null, response);
                return await response.Content.ReadAsAsync<Demo1>();
            }
            catch (Exception ex)
            {
                // 记录未捕获的异常
                if (!(ex is ApiException))
                {
                    await LogApiRequestAsync("DELETE", url, null, null, ex.Message);
                }
                throw;
            }
        }

        //
        private async Task<string> ExtractErrorMessage(HttpResponseMessage response, string errorContent)
        {
            try
            {
                // 首先尝试解析 JSON 格式的错误
                dynamic jsonObject = JsonConvert.DeserializeObject(errorContent);

                // 处理 ASP.NET Core 验证错误格式（新增、修改操作）
                if (jsonObject != null && jsonObject.errors != null)
                {
                    var errorBuilder = new StringBuilder();
                    foreach (var error in jsonObject.errors)
                    {
                        foreach (var value in error.Value)
                        {
                            errorBuilder.AppendLine(value.ToString());
                        }
                    }
                    return errorBuilder.ToString().Trim();
                }

                // 处理其他标准错误格式
                if (jsonObject != null)
                {
                    if (jsonObject.detail != null)
                        return jsonObject.detail.ToString();

                    if (jsonObject.message != null)
                        return jsonObject.message.ToString();

                    if (jsonObject.title != null)
                        return jsonObject.title.ToString();

                    // 添加更多错误字段检查
                    if (jsonObject.error != null)
                        return jsonObject.error.ToString();

                    if (jsonObject.error_description != null)
                        return jsonObject.error_description.ToString();
                }
            }
            catch (JsonException)
            {
                // 如果不是 JSON，尝试从纯文本错误中提取有用信息
                string processedError = ProcessPlainTextError(errorContent);
                return processedError;
            }
            catch (Exception ex)
            {
                // 捕获其他异常
                return $"解析错误信息失败: {ex.Message}, 原始内容: {errorContent}";
            }

            // 如果所有解析都失败，尝试处理纯文本错误
            return ProcessPlainTextError(errorContent);
        }
        
        private string ProcessPlainTextError(string errorContent)
        {
            try
            {
                string trimmedContent = errorContent.Trim();
                
                // 尝试提取常见异常类型后面的具体错误信息
                // 如: System.ArgumentException: 没有找到该条记录
                string[] exceptionTypes = new string[]
                {
                    "ArgumentException: ",
                    "Exception: ",
                    "InvalidOperationException: ",
                    "NullReferenceException: ",
                    "System.Exception: ",
                    "System.ArgumentException: "
                };
                
                foreach (string exceptionType in exceptionTypes)
                {
                    if (trimmedContent.Contains(exceptionType))
                    {
                        int startIndex = trimmedContent.IndexOf(exceptionType) + exceptionType.Length;
                        
                        // 查找换行符或下一个异常类型标记来确定结束位置
                        int endIndex = trimmedContent.IndexOfAny(new char[] { '\n', '\r' }, startIndex);
                        
                        if (endIndex > startIndex)
                        {
                            return trimmedContent.Substring(startIndex, endIndex - startIndex).Trim();
                        }
                        else
                        {
                            return trimmedContent.Substring(startIndex).Trim();
                        }
                    }
                }
                
                // 如果没有找到特定的异常类型，返回原始内容
                return trimmedContent;
            }
            catch
            {
                // 如果处理过程中出错，返回原始内容
                return errorContent.Trim();
            }
        }

        // 自定义异常类
        public class ApiException : Exception
        {
            public string ErrorType { get; }
            public int StatusCode { get; }

            public ApiException(string message, string errorType, int statusCode) : base(message)
            {
                ErrorType = errorType;
                StatusCode = statusCode;
            }
        }
    }
}