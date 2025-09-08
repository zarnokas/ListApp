using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;

namespace ListApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ListLogic mainList;
        private bool toggleEdit = false;
        private int editIndex;

        public MainWindow()
        {
            mainList = new ListLogic();      
            InitializeComponent();
            lstItems.ItemsSource = mainList.getItemsList();
        }

        private void btnPasteClipboard_Click(object sender, RoutedEventArgs e)
        {
            mainList.pasteFromClipboard();
        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            if (toggleEdit)
            {
                mainList.updateEntry(boxUserInput.Text, editIndex);
                toggleEdit = false;
                btnAddNew.Content = "Add New";
            }
            else if (boxUserInput.Text.Length > 0) 
            {
                mainList.addNewEntry(boxUserInput.Text);
            }
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            mainList.removeItem(lstItems.SelectedIndex);
        }

        private void btnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            if (lstItems.SelectedItems.Count > 0)
            {
                editIndex = lstItems.SelectedIndex;
                toggleEdit = true;
                boxUserInput.Text = mainList.getEntryValue(editIndex);
                btnAddNew.Content = "Update";
                Debug.WriteLine($"Editing item at position {lstItems.SelectedIndex}");
            }
        }
    }
}