using DofYonetimSistemi.Models.Dof;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DofYonetimSistemi.Documents
{
    public class DofReportDocument : IDocument
    {
        private readonly DofRecord _record;

        private const string PrimaryColor = "#173B57";
        private const string SecondaryColor = "#2563EB";
        private const string TextColor = "#1E293B";
        private const string MutedColor = "#64748B";
        private const string BorderColor = "#DCE3EA";
        private const string SectionColor = "#EFF4F8";
        private const string SuccessColor = "#15803D";
        private const string SuccessBackground = "#F0FDF4";
        private const string DangerColor = "#B91C1C";
        private const string DangerBackground = "#FEF2F2";

        public DofReportDocument(DofRecord record)
        {
            _record = record;
        }

        public DocumentMetadata GetMetadata()
        {
            return new DocumentMetadata
            {
                Title = $"{_record.DofNumber} DÖF Raporu",
                Author = "DÖF Yönetim Sistemi",
                Subject = "Düzeltici ve Önleyici Faaliyet Raporu"
            };
        }

        public DocumentSettings GetSettings()
        {
            return DocumentSettings.Default;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.PageColor(Colors.White);

                page.DefaultTextStyle(style =>
                    style
                        .FontSize(9)
                        .FontColor(TextColor));

                page.Header()
                    .Element(ComposeHeader);

                page.Content()
                    .PaddingVertical(10)
                    .Element(ComposeContent);

                page.Footer()
                    .Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            var isCompleted =
                _record.Status == DofStatus.Closed;

            var resultColor = isCompleted
                ? SuccessColor
                : DangerColor;

            var resultText = isCompleted
                ? "TAMAMLANDI"
                : "REDDEDİLDİ";

            container
                .Background(PrimaryColor)
                .Padding(10)
                .Row(row =>
                {
                    row.RelativeItem()
                        .Column(column =>
                        {
                            column.Item()
                                .Text("DÖF YÖNETİM SİSTEMİ")
                                .FontSize(9)
                                .FontColor("#C8D8E5")
                                .SemiBold();

                            column.Item()
                                .PaddingTop(3)
                                .Text("DÜZELTİCİ VE ÖNLEYİCİ FAALİYET RAPORU")
                                .FontSize(12)
                                .FontColor(Colors.White)
                                .Bold();

                            column.Item()
                                .PaddingTop(3)
                                .Text(_record.DofNumber)
                                .FontSize(10)
                                .FontColor("#DCEAF5");
                        });

                    row.AutoItem()
                        .AlignMiddle()
                        .Background(resultColor)
                        .PaddingHorizontal(10)
                        .PaddingVertical(6)
                        .Text(resultText)
                        .FontSize(9)
                        .FontColor(Colors.White)
                        .Bold();
                });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                column.Spacing(7);

                column.Item()
                    .Element(ComposeResultSummary);

                column.Item()
                    .Element(ComposeBasicSummary);

                if (_record.Status == DofStatus.Closed)
                {
                    column.Item()
                        .Element(ComposeRelevantUsers);

                    column.Item()
                        .Element(ComposeRootCauseSummary);

                    column.Item()
                        .Element(ComposeActionPlanSummary);
                }
            });
        }
        private void ComposeResultSummary(IContainer container)
        {
            var isCompleted =
                _record.Status == DofStatus.Closed;

            var rejectionDecision =
                _record.QualityApprovals
                    .Where(x =>
                        x.Decision ==
                        QualityApprovalDecision.Rejected)
                    .OrderByDescending(x => x.DecidedAt)
                    .FirstOrDefault();

            var resultColor = isCompleted
                ? SuccessColor
                : DangerColor;

            var resultBackground = isCompleted
                ? SuccessBackground
                : DangerBackground;

            var resultTitle = isCompleted
                ? "DÖF başarıyla tamamlanarak kapatılmıştır."
                : "DÖF kalite incelemesi sonucunda reddedilmiştir.";

            var resultNote = isCompleted
                ? _record.ClosureApproval?.ClosureNote
                : rejectionDecision?.Comment;

            var resultUser = isCompleted
                ? _record.ClosureApproval?.ApprovedByUser.FullName
                : rejectionDecision?.DecidedByUser.FullName;

            DateTime? resultDate = isCompleted
                ? _record.ClosureApproval?.ApprovedAt
                : rejectionDecision?.DecidedAt;

            container
                .BorderLeft(5)
                .BorderColor(resultColor)
                .Background(resultBackground)
                .Padding(9)
                .Column(column =>
                {
                    column.Spacing(4);

                    column.Item()
                        .Text(resultTitle)
                        .FontSize(9.5f)
                        .FontColor(resultColor)
                        .Bold();

                    column.Item()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            ResultCell(
                                table.Cell(),
                                "İşlemi Yapan",
                                resultUser ?? "-",
                                resultColor);

                            ResultCell(
                                table.Cell(),
                                "Sonuç Tarihi",
                                resultDate?.ToLocalTime()
                                    .ToString("dd.MM.yyyy HH:mm")
                                    ?? "-",
                                resultColor);
                        });

                    column.Item()
                        .PaddingTop(3)
                        .Text("Açıklama")
                        .FontSize(8)
                        .FontColor(MutedColor)
                        .SemiBold();

                    column.Item()
                        .Text(resultNote ?? "-")
                        .FontSize(9)
                        .LineHeight(1.3f);
                });
        }

        private void ComposeBasicSummary(IContainer container)
        {
            Section(
                container,
                "1. DÖF VE ORGANİZASYON BİLGİLERİ",
                column =>
                {
                    column.Item()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            InfoCell(
                                table.Cell(),
                                "DÖF Numarası",
                                _record.DofNumber);

                            InfoCell(
                                table.Cell(),
                                "DÖF Türü",
                                _record.DofType);

                            InfoCell(
                                table.Cell(),
                                "Kategori",
                                _record.Category);

                            InfoCell(
                                table.Cell(),
                                "İşlem Kaynağı",
                                _record.ProcessSource);

                            InfoCell(
                                table.Cell(),
                                "Tespit Tarihi",
                                _record.DetectionDate
                                    .ToString("dd.MM.yyyy"));

                            InfoCell(
                                table.Cell(),
                                "Bildirim Şekli",
                                _record.NotificationMethod);

                            InfoCell(
                                table.Cell(),
                                "Şirket",
                                _record.Company.Name);

                            InfoCell(
                                table.Cell(),
                                "Üretim Yeri",
                                _record.ProductionSite.Name);

                            InfoCell(
                                table.Cell(),
                                "Departman",
                                _record.Department.Name);

                            InfoCell(
                                table.Cell(),
                                "Oluşturan",
                                _record.CreatedByUser.FullName);

                            InfoCell(
                                table.Cell(),
                                "Oluşturulma Tarihi",
                                _record.CreatedAt
                                    .ToLocalTime()
                                    .ToString("dd.MM.yyyy HH:mm"));

                            InfoCell(
                                table.Cell(),
                                "Fabrika",
                                _record.Factory.Name);
                        });

                    column.Item()
                        .PaddingTop(6)
                        .Text(_record.Title)
                        .FontSize(9)
                        .FontColor(PrimaryColor)
                        .Bold();

                    column.Item()
                        .PaddingTop(3)
                        .Text(_record.Description)
                        .FontSize(8)
                        .LineHeight(1.2f);
                });
        }

        private void ComposeRelevantUsers( IContainer container)
        {
            var departmentAssignment =
                _record.DepartmentAssignments
                    .OrderByDescending(x => x.AssignedAt)
                    .FirstOrDefault();

            var solutionAssignment =
                _record.SolutionTeamAssignments
                    .OrderByDescending(x => x.AssignedAt)
                    .FirstOrDefault();

            var actionResponsibleUsers =
                _record.ActionPlanItems
                    .Select(x => x.ResponsibleUser.FullName)
                    .Distinct()
                    .ToList();

            var actionUsersText =
                actionResponsibleUsers.Any()
                    ? string.Join(", ", actionResponsibleUsers)
                    : "-";

            Section(
                container,
                "2. İLGİLİ KULLANICILAR",
                column =>
                {
                    column.Item()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            InfoCell(
                                table.Cell(),
                                "Atanan Departman Kullanıcısı",
                                departmentAssignment?
                                    .AssignedManager.FullName);

                            InfoCell(
                                table.Cell(),
                                "Çözüm Ekibi Lideri",
                                solutionAssignment?
                                    .SolutionManager.FullName);

                            InfoCell(
                                table.Cell(),
                                "Aksiyon Sorumluları",
                                actionUsersText);
                        });
                });
        }

        private void ComposeRootCauseSummary( IContainer container)
        {
            Section(
                container,
                "3. KÖK NEDEN ANALİZİ",
                column =>
                {
                    if (_record.RootCauseAnalysis == null)
                    {
                        column.Item()
                            .Text("Kök neden analizi bulunmamaktadır.")
                            .FontSize(8)
                            .FontColor(MutedColor);

                        return;
                    }

                    column.Item()
                        .Text(_record.RootCauseAnalysis.RootCause)
                        .FontSize(8.5f)
                        .FontColor(PrimaryColor)
                        .Bold();

                    column.Item()
                        .PaddingTop(3)
                        .Text(_record.RootCauseAnalysis.Explanation)
                        .FontSize(8)
                        .LineHeight(1.2f);
                });
        }

        private void ComposeActionPlanSummary(
    IContainer container)
        {
            Section(
                container,
                "4. AKSİYON PLANI VE UYGULAMA SONUÇLARI",
                column =>
                {
                    if (!_record.ActionPlanItems.Any())
                    {
                        column.Item()
                            .Text("Aksiyon planı bulunmamaktadır.")
                            .FontSize(8)
                            .FontColor(MutedColor);

                        return;
                    }

                    column.Item()
                        .Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2.2f);
                                columns.RelativeColumn();
                                columns.ConstantColumn(48);
                                columns.ConstantColumn(63);
                                columns.RelativeColumn(1.8f);
                            });

                            table.Header(header =>
                            {
                                CompactHeaderCell(
                                    header.Cell(),
                                    "Aksiyon");

                                CompactHeaderCell(
                                    header.Cell(),
                                    "Sorumlu");

                                CompactHeaderCell(
                                    header.Cell(),
                                    "Öncelik");

                                CompactHeaderCell(
                                    header.Cell(),
                                    "Hedef Tarih");

                                CompactHeaderCell(
                                    header.Cell(),
                                    "Uygulama Sonucu");
                            });

                            foreach (var action in
                                _record.ActionPlanItems
                                    .OrderBy(x =>
                                        x.PlannedCompletionDate))
                            {
                                var priorityText =
                                    action.Priority switch
                                    {
                                        ActionPriority.Low => "Düşük",
                                        ActionPriority.Medium => "Orta",
                                        ActionPriority.High => "Yüksek",
                                        _ => "-"
                                    };

                                var completionUser =
                                    action.CompletedByUser?.FullName;

                                var completionDate =
                                    action.CompletedAt?
                                        .ToLocalTime()
                                        .ToString("dd.MM.yyyy");

                                var completionResult =
                                    action.CompletionDescription
                                    ?? "Tamamlandı";

                                if (!string.IsNullOrWhiteSpace(
                                    completionUser))
                                {
                                    completionResult +=
                                        $"\n{completionUser}";
                                }

                                if (!string.IsNullOrWhiteSpace(
                                    completionDate))
                                {
                                    completionResult +=
                                        $" - {completionDate}";
                                }

                                CompactCell(
                                    table.Cell(),
                                    action.ActionDescription);

                                CompactCell(
                                    table.Cell(),
                                    action.ResponsibleUser.FullName);

                                CompactCell(
                                    table.Cell(),
                                    priorityText);

                                CompactCell(
                                    table.Cell(),
                                    action.PlannedCompletionDate
                                        .ToString("dd.MM.yyyy"));

                                CompactCell(
                                    table.Cell(),
                                    completionResult);
                            }
                        });
                });
        }

        private void ComposeFooter(IContainer container)
        {
            container
                .BorderTop(1)
                .BorderColor(BorderColor)
                .PaddingTop(8)
                .Row(row =>
                {
                    row.RelativeItem()
                        .Text(text =>
                        {
                            text.Span("Rapor oluşturulma tarihi: ")
                                .FontColor(MutedColor);

                            text.Span(
                                DateTime.Now
                                    .ToString("dd.MM.yyyy HH:mm"))
                                .SemiBold();
                        });

                    row.AutoItem()
                        .Text(text =>
                        {
                            text.Span("Sayfa ")
                                .FontColor(MutedColor);

                            text.CurrentPageNumber()
                                .SemiBold();

                            text.Span(" / ")
                                .FontColor(MutedColor);

                            text.TotalPages()
                                .SemiBold();
                        });
                });
        }

        private static void Section(
            IContainer container,
            string title,
            Action<ColumnDescriptor> content)
        {
            container
                .Border(1)
                .BorderColor(BorderColor)
                .Column(section =>
                {
                    section.Item()
                        .Background(SectionColor)
                        .PaddingHorizontal(8)
                        .PaddingVertical(6)
                        .Text(title)
                        .FontSize(9)
                        .FontColor(PrimaryColor)
                        .Bold();

                    section.Item()
                        .Padding(8)
                        .Column(content);
                });
        }

        private static void CompactHeaderCell( IContainer container, string text)
        {
            container
                .Background(PrimaryColor)
                .PaddingHorizontal(5)
                .PaddingVertical(5)
                .Text(text)
                .FontSize(7.5f)
                .FontColor(Colors.White)
                .SemiBold();
        }

        private static void CompactCell(
            IContainer container,
            string? value,
            bool bold = false)
        {
            var cell = container
                .BorderBottom(1)
                .BorderColor(BorderColor)
                .PaddingHorizontal(5)
                .PaddingVertical(5);

            if (bold)
            {
                cell.Text(value ?? "-")
                    .FontSize(7.5f)
                    .SemiBold();
            }
            else
            {
                cell.Text(value ?? "-")
                    .FontSize(7.5f);
            }
        }

        private static void InfoCell(
            IContainer container,
            string label,
            string? value)
        {
            container
                .BorderBottom(1)
                .BorderColor(BorderColor)
                .PaddingVertical(4)
                .PaddingHorizontal(5)
                .Column(column =>
                {
                    column.Item()
                        .Text(label)
                        .FontSize(7.5f)
                        .FontColor(MutedColor)
                        .SemiBold();

                    column.Item()
                        .PaddingTop(2)
                        .Text(value ?? "-")
                        .FontSize(9)
                        .SemiBold();
                });
        }

        private static void ResultCell(
            IContainer container,
            string label,
            string value,
            string color)
        {
            container
                .PaddingVertical(4)
                .Column(column =>
                {
                    column.Item()
                        .Text(label)
                        .FontSize(7.5f)
                        .FontColor(MutedColor)
                        .SemiBold();

                    column.Item()
                        .PaddingTop(2)
                        .Text(value)
                        .FontSize(9)
                        .FontColor(color)
                        .SemiBold();
                });
        }
    }
}