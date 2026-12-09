namespace TestApi;

/// <summary>Ответ с токеном доступа.</summary>
/// <param name="Token">JWT для заголовка Authorization: Bearer &lt;token&gt;.</param>
public record TokenResponse(string Token);

/// <summary>Ошибка при обращении к отсутствующей записи.</summary>
/// <param name="Message">Описание ошибки.</param>
public record ApiError(string Message);
