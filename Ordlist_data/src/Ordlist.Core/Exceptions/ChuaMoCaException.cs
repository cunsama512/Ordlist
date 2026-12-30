namespace Ordlist.Core.Exceptions;

/// <summary>Thu ngân chưa mở ca nên chưa được thu tiền. Màn hình hỏi tiền đầu ca, mở ca rồi cho làm tiếp.</summary>
public class ChuaMoCaException() : LoiNghiepVuException("Bạn cần mở ca và nhập tiền đầu ca trước khi thu tiền.");
