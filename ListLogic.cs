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

        /// <summary>
        /// Checks if the list already contains provided string.
        /// The comparison uses "OrdinalIngnoreCase" for matching strings.
        /// </summary>
        /// <param name="newEntry">String that you want to compare with other entries in the list</param>
        /// <returns></returns>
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

        /// <summary>
        /// Add new item (string) to the list. 
        /// Has no restrictions and tries to directly add provided value.
        /// </summary>
        /// <param name="newEntry">String you want to add</param>
        /// <returns>Returns true if succesfull</returns>
        internal bool addNewEntry(string newEntry)
        {
            itemsList.Add(newEntry);
            return true;
        }

        /// <summary>
        /// Gets value from the list with provided index.
        /// </summary>
        /// <param name="index">Index of the position in the list</param>
        /// <returns>String value of the entry in the indexed place</returns>
        internal string getEntryValue(int index)
        {
            return itemsList[index];
        }

        /// <summary>
        /// Updates the value of entry in the provided index position.
        /// </summary>
        /// <param name="newEntry">New value</param>
        /// <param name="updateIndex">Index of the position to be updated</param>
        /// <returns>Returns true if succesfull</returns>
        internal bool updateEntry(string newEntry, int updateIndex)
        {
            itemsList[updateIndex] = newEntry;
            return true;
        }

        /// <summary>
        /// Removes item from the provided position.
        /// Checks if index is less or equal to 0 first before trying to remove.
        /// </summary>
        /// <param name="removeIndex">Index of the position to remove item</param>
        /// <returns>True or false based on success or failure.</returns>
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
