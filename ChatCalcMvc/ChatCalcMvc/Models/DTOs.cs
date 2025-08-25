namespace ChatCalcMvc.Models;

public record LoginRequest(string Username, string Password);
public record CalcRequest(string Expression);
public record CalcResponse(bool Ok, string? Error, string? Expression, string? Result, string? ResultWords, DateTime AtUtc);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
