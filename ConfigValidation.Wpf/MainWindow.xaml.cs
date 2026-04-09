using ConfigValidation.Core;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using CoreValidationResult = ConfigValidation.Core.ValidationResult;


namespace ConfigValidation.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IXmlValidator _validator = new XmlSchemaValidator();

        public ObservableCollection<ValidationMessage> Messages { get; set; }
               = new ObservableCollection<ValidationMessage>();

        private ICollectionView _messagesView;
        public MainWindow()
        {
            InitializeComponent();

            _messagesView = CollectionViewSource.GetDefaultView(Messages);
            ResultsDataGrid.ItemsSource = _messagesView;


        }
        private bool SeverityFilter(object obj)
        {
            var message = obj as ValidationMessage;
            if (message == null)
                return false;

            var item = SeverityFilterComboBox.SelectedItem as ComboBoxItem;
            if (item == null)
                return true;

            string filter = item.Content.ToString();

            if (filter == "Errors")
                return message.Severity == ValidationSeverity.Error;

            if (filter == "Warnings")
                return message.Severity == ValidationSeverity.Warning;

            if (filter == "Info")
                return message.Severity == ValidationSeverity.Info;

            return true;
        }
        private void SeverityFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_messagesView == null)
                return;

            _messagesView.Filter = SeverityFilter;
        }

        private void BrowseXmlButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                XmlPathTextBox.Text = dialog.FileName;
            }
        }
        private void BrowseXsdButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "XSD-Dateien (*.xsd)|*.xsd|Alle Dateien (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                XsdPathTextBox.Text = dialog.FileName;
            }
        }
        private void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            Messages.Clear();

            string xmlPath = XmlPathTextBox.Text;
            string schemaPath = string.IsNullOrWhiteSpace(XsdPathTextBox.Text)
                ? null
                : XsdPathTextBox.Text;

            var result = _validator.Validate(xmlPath, schemaPath);

            foreach (var message in result.Messages)
            {
                Messages.Add(message);
            }

            UpdateStatus(result);

            _messagesView.Refresh();
        }
        private void UpdateStatus(CoreValidationResult result)
        {
            if (result == null)
            {
                StatusTextBlock.Text = "Noch nicht geprüft";
                ErrorCountTextBlock.Text = "0";
                WarningCountTextBlock.Text = "0";
                InfoCountTextBlock.Text = "0";
                return;
            }

            StatusTextBlock.Text = result.IsValid
                ? "VALID"
                : "INVALID";

            ErrorCountTextBlock.Text = result.ErrorCount.ToString();
            WarningCountTextBlock.Text = result.WarningCount.ToString();
            InfoCountTextBlock.Text = result.InfoCount.ToString();
        }


    }
}
