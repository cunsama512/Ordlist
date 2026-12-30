namespace Ordlist.Core.Exceptions;

/// <summary>Thao tác bị từ chối vì quy tắc bán hàng. Message hiện thẳng được cho người dùng.</summary>
public class LoiNghiepVuException(string message) : Exception(message);
