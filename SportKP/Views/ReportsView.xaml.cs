using ClosedXML.Excel;
using Microsoft.Win32; 
using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SportKP.Views
{
    public class ReportInfo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
    }

    public partial class ReportsView : UserControl
    {
        private readonly ReportRepository _repo = new();
        private readonly ClubRepository _clubRepo = new();
        private readonly CompetitionRepository _compRepo = new();

        public ReportsView(User user)
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            var reports = new List<ReportInfo>
            {
                new() { Id = 1, Title = "1. Спортсмены из клуба" },
                new() { Id = 2, Title = "2. Соревнования за период" },
                new() { Id = 3, Title = "3. Участники соревнования" },
                new() { Id = 4, Title = "4. Тренеры с тренировками в месяце" },
                new() { Id = 5, Title = "5. Клубы с мин. кол-вом спортсменов" },
                new() { Id = 6, Title = "6. Награды по типу" },
                new() { Id = 7, Title = "7. Полное расписание соревнований" },
                new() { Id = 8, Title = "8. ФИО и стаж спортсменов" },
                new() { Id = 9, Title = "9. Тренировки в месяц" },
                new() { Id = 10, Title = "10. Соревнования по уровням (сводная)" },
                new() { Id = 11, Title = "11. Рейтинг клубов по наградам" },
                new() { Id = 12, Title = "12. Тренеры с > N тренировок" },
                new() { Id = 13, Title = "13. Соревнования клуба" },
                new() { Id = 14, Title = "14. Спортсмены со стажем выше среднего" }
            };
            ReportsList.ItemsSource = reports;

            try
            {
                ClubBox.ItemsSource = await _clubRepo.GetAllAsync();
                CompetitionBox.ItemsSource = await _compRepo.GetAllAsync(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}");
            }
        }

        private void ReportsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ReportsList.SelectedItem is not ReportInfo report) return;

            ReportTitle.Text = report.Title;
            ParamsPanel.Visibility = Visibility.Visible;

            ClubParamPanel.Visibility = Visibility.Collapsed;
            DateParamPanel.Visibility = Visibility.Collapsed;
            CompetitionParamPanel.Visibility = Visibility.Collapsed;
            MonthParamPanel.Visibility = Visibility.Collapsed;
            NumberParamPanel.Visibility = Visibility.Collapsed;
            AwardParamPanel.Visibility = Visibility.Collapsed;

            switch (report.Id)
            {
                case 1:
                case 13:
                case 14:
                    ClubParamPanel.Visibility = Visibility.Visible;
                    break;

                case 2:
                    DateParamPanel.Visibility = Visibility.Visible;
                    break;

                case 3:
                    CompetitionParamPanel.Visibility = Visibility.Visible;
                    break;

                case 4:
                case 9:
                    MonthParamPanel.Visibility = Visibility.Visible;
                    MonthBox.SelectedIndex = 0;
                    YearBox.Text = DateTime.Today.Year.ToString();
                    break;

                case 5:
                case 12: 
                    NumberParamPanel.Visibility = Visibility.Visible;
                    NumberLabel.Text = report.Id == 5 ? "Мин. спортсменов:" : "Мин. тренировок:";
                    NumberBox.Text = "1";
                    break;

                case 6:
                    AwardParamPanel.Visibility = Visibility.Visible;
                    AwardBox.SelectedIndex = 0;
                    break;

                default:
                    break;
            }
        }

        private async void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (ReportsList.SelectedItem is not ReportInfo report) return;

            var parameters = new Dictionary<string, object>();

            try
            {
                switch (report.Id)
                {
                    case 1:
                    case 13: 
                    case 14:
                        if (ClubBox.SelectedValue == null) throw new Exception("Выберите клуб.");
                        parameters.Add("clubId", ClubBox.SelectedValue);
                        break;

                    case 2:
                        if (StartDateBox.SelectedDate == null || EndDateBox.SelectedDate == null)
                            throw new Exception("Выберите обе даты.");
                        parameters.Add("startDate", StartDateBox.SelectedDate.Value);
                        parameters.Add("endDate", EndDateBox.SelectedDate.Value);
                        break;

                    case 3:
                        if (CompetitionBox.SelectedValue == null) throw new Exception("Выберите соревнование.");
                        parameters.Add("competitionId", CompetitionBox.SelectedValue);
                        break;

                    case 4:
                    case 9: 
                        if (MonthBox.SelectedItem == null || !int.TryParse(YearBox.Text, out int year))
                            throw new Exception("Введите корректный месяц и год.");
                        parameters.Add("month", int.Parse((MonthBox.SelectedItem as ComboBoxItem).Tag.ToString()));
                        parameters.Add("year", year);
                        break;

                    case 5:
                    case 12: 
                        if (!int.TryParse(NumberBox.Text, out int minCount))
                            throw new Exception("Введите число.");
                        parameters.Add(report.Id == 5 ? "minCount" : "count", minCount);
                        break;

                    case 6:
                        if (AwardBox.SelectedItem == null) throw new Exception("Выберите тип награды.");
                        parameters.Add("awardType", (AwardBox.SelectedItem as ComboBoxItem).Tag.ToString());
                        break;
                }

                ReportGrid.ItemsSource = null;
                ReportGrid.Columns.Clear();

                var data = await _repo.ExecuteReportAsync(report.Id, parameters);

                if (data.Count > 0 && data[0] is IDictionary<string, object> firstRow)
                {
                    foreach (var key in firstRow.Keys)
                    {
                        ReportGrid.Columns.Add(new DataGridTextColumn
                        {
                            Header = key,
                            Binding = new Binding($"[{key}]")
                        });
                    }
                }

                ReportGrid.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (ReportGrid.ItemsSource == null || ReportGrid.Items.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта. Сначала сформируйте отчет.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Сохранить отчет",
                FileName = "Отчет_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm")
            };

            if (sfd.ShowDialog() == true)
            {
                try
                {
                    using var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Отчет");

                    int colIndex = 1;
                    foreach (var column in ReportGrid.Columns)
                    {
                        worksheet.Cell(1, colIndex).Value = column.Header.ToString();
                        worksheet.Cell(1, colIndex).Style.Font.Bold = true;
                        worksheet.Cell(1, colIndex).Style.Fill.BackgroundColor = XLColor.LightGray;
                        colIndex++;
                    }

                    int rowIndex = 2;
                    foreach (var item in ReportGrid.Items)
                    {
                        if (item is IDictionary<string, object> rowData)
                        {
                            colIndex = 1;
                            foreach (var column in ReportGrid.Columns)
                            {
                                string columnName = column.Header.ToString();
                                if (rowData.ContainsKey(columnName))
                                {
                                    worksheet.Cell(rowIndex, colIndex).Value = rowData[columnName]?.ToString();
                                }
                                colIndex++;
                            }
                        }
                        rowIndex++;
                    }

                    worksheet.Columns().AdjustToContents();

                    workbook.SaveAs(sfd.FileName);

                    MessageBox.Show("Отчет успешно сохранен в Excel!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        } 
    }
}