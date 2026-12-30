namespace Ordlist.Core.Exceptions;

/// <summary>Lỗi khi làm việc với CSDL. Message là câu tiếng Việt có thể hiện thẳng cho người dùng.</summary>
public class LoiCsdlException : Exception
{
    public LoiCsdlException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }
}
