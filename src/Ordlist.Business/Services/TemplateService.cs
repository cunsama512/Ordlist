using System;
using System.Collections.Generic;
using Ordlist.Core.Entities;
using Ordlist.Data.Repositories;

namespace Ordlist.Business.Services
{
    public class TemplateService
    {
        private readonly TemplateRepository _repo;

        public TemplateService(TemplateRepository repo)
        {
            _repo = repo;
        }

        public List<MenuTemplate> GetTemplates(bool activeOnly = true) => _repo.GetTemplates(activeOnly);

        public (bool Success, string Message) SaveTemplate(MenuTemplate template)
        {
            if (string.IsNullOrWhiteSpace(template.TemplateCode))
                return (false, "Mã combo/thực đơn mẫu không được để trống!");
            if (string.IsNullOrWhiteSpace(template.TemplateName))
                return (false, "Tên combo/thực đơn mẫu không được để trống!");
            if (template.Items.Count == 0)
                return (false, "Thực đơn mẫu phải có ít nhất 1 món thành phần!");

            try
            {
                template.TemplateId = _repo.SaveTemplate(template);
                return (true, $"Đã lưu thực đơn mẫu [{template.TemplateCode}] {template.TemplateName}.");
            }
            catch (Exception ex) when (ex.Message.Contains("UNIQUE"))
            {
                return (false, $"Mã thực đơn mẫu '{template.TemplateCode}' đã tồn tại!");
            }
        }

        public void DeleteTemplate(int templateId) => _repo.DeleteTemplate(templateId);
    }
}
