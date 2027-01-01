using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Cho máy đang mở biết dữ liệu dùng chung có đổi không và tài khoản của mình còn dùng được không.</summary>
public class ThayDoiService(IThayDoiRepository repository)
{
    /// <summary>Không kiểm tra quyền: vai trò nào cũng cần hỏi, và người bị khóa phải nhận được câu trả lời.</summary>
    public TinThayDoi Hoi(int maNguoi, int? daBiet) => repository.Hoi(maNguoi, daBiet);
}
