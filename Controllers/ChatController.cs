using ChatCalculator.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatCalculator.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpGet]
        public async Task<IActionResult> Chat()
        {
            var username = User.Identity?.Name ?? "";
            var history = await _chatService.GetUserHistoryAsync(username);
            return View(history);
        }

        [HttpPost]
        public async Task<IActionResult> SendExpression([FromBody] ExpressionRequest request)
        {
            var username = User.Identity?.Name ?? "";
            var (result, words) = await _chatService.EvaluateAsync(username, request.Expression);
            return Json(new { result, resultWords = words });
        }
    }

    // DTO for AJAX request body
    public class ExpressionRequest
    {
        public string Expression { get; set; } = null!;
    }

}
