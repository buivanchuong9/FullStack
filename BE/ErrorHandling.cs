using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BE;

// Mọi lỗi của API đều trả về { code, message }
public static class ErrorHandling
{
    // dữ liệu gửi lên sai (thiếu, sai định dạng, ngoài khoảng cho phép) -> 400
    public static IActionResult InvalidInput(ActionContext context)
    {
        var errors = context.ModelState.Where(x => x.Value!.Errors.Count > 0).ToList();

        // khóa bắt đầu bằng "$" nghĩa là JSON sai kiểu, ví dụ gửi chữ vào ô số
        var wrongType = errors.Where(x => x.Key.StartsWith('$')).Select(x => x.Key.TrimStart('$', '.')).ToList();

        var message = wrongType.Count > 0
            ? "Dữ liệu sai định dạng hoặc bị bỏ trống ở trường: " + string.Join(", ", wrongType)
            : string.Join("; ", errors.SelectMany(x => x.Value!.Errors).Select(e => e.ErrorMessage));

        return new BadRequestObjectResult(new { code = 400, message });
    }

    // lỗi không lường trước (code bị exception)
    public static Task HandleException(HttpContext context)
    {
        var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (code, message) = error switch
        {
            _ when error is NpgsqlException { InnerException: System.Net.Sockets.SocketException }
                    || error?.InnerException is NpgsqlException { InnerException: System.Net.Sockets.SocketException }
                => (503, "Không kết nối được database, hãy chạy docker compose up -d"),
            DbUpdateException => (409, "Không lưu được vì dữ liệu bị trùng hoặc đang liên kết với dữ liệu khác"),
            BadHttpRequestException bad => (bad.StatusCode, "Yêu cầu gửi lên không đọc được hoặc quá lớn"),
            _ => (500, "Lỗi máy chủ, xem chi tiết ở terminal đang chạy BE")
        };

        // lúc đang code thì gửi kèm nội dung lỗi để biết đường sửa
        var development = context.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment();
        var detail = development ? error?.GetBaseException().Message : null;

        context.Response.StatusCode = code;
        return context.Response.WriteAsJsonAsync(new { code, message, detail });
    }

    // các mã lỗi chưa có nội dung thì thêm câu giải thích
    public static Task DescribeStatus(HttpResponse response)
    {
        var request = response.HttpContext.Request;
        var call = $"{request.Method} {request.Path}";
        var message = response.StatusCode switch
        {
            401 => "Bạn chưa đăng nhập hoặc phiên đã hết hạn",
            403 => "Vai trò của bạn không được dùng chức năng này",
            404 => $"BE không có đường dẫn {call}",
            405 => $"BE không hỗ trợ {call}. Nếu vừa sửa code BE thì hãy khởi động lại BE",
            415 => $"Sai kiểu dữ liệu gửi lên {call}",
            _ => $"Yêu cầu {call} không thực hiện được"
        };
        return response.WriteAsJsonAsync(new { code = response.StatusCode, message });
    }
}
