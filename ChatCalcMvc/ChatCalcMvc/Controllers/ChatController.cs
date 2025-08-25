using Microsoft.AspNetCore.Mvc;

namespace ChatCalcMvc.Controllers;

public class ChatController : Controller
{
    public IActionResult Index() => View();
}
