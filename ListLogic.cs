using System.Collections.ObjectModel;
using System.Windows;

namespace ListApp
{
    internal class ListLogic
    {
        private ObservableCollection<string> itemsList;

        public ListLogic() 
        { 
            itemsList = new ObservableCollection<string>();
        }

        internal bool containsStringDuplicates(string newEntry)
        {
            foreach (string entry in itemsList)
            {
                //Check if strings are the same ignoring their formatting
                if (entry.Equals(newEntry, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        internal bool addNewEntry(string newEntry)
        {
            itemsList.Add(newEntry);
            return true;
        }

        internal string getEntryValue(int index)
        {
            return itemsList[index];
        }

        internal bool updateEntry(string newEntry, int updateIndex)
        {
            itemsList[updateIndex] = newEntry;
            return true;
        }

        internal bool removeItem(int removeIndex)
        {
            try
            {
                if (removeIndex <= 0) return false;
                itemsList.RemoveAt(removeIndex);
                return true;
            }
            catch
            {   //In case things go wrong return false
                return false;
            }
        }

        /// <summary>
        /// Method to paste contents from clipboard into a list. 
        /// Method checks if clipboard is empty and if not, if its contents are already in the list before copying them over.
        /// After succesfull pasting it clears the clipboard of any content it had.
        /// </summary>
        internal bool pasteFromClipboard()
        {
            //Check if clipboard has anything and compare if the value is already in the list
            if (Clipboard.ContainsText() && !containsStringDuplicates(Clipboard.GetText()))
            {
                itemsList.Add(Clipboard.GetText());
                Clipboard.Clear();
            }
            return true;
        }

        /// <summary>
        /// Method for getting observable list and binding it to a control. Shouldn't be used for anything else.
        /// </summary>
        /// <returns>ObservableCollection<string></returns>
        internal ObservableCollection<string> getItemsList()
        {
            return itemsList;
        }

    }
}
