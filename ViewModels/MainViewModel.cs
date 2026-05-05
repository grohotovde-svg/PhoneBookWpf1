using PhoneBook.Models;
using PhoneBookWpf.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogs;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                if (Set(ref _name, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set
            {
                if (Set(ref _phone, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set
            {
                if (Set(ref _selectedContact, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }


        public MainViewModel(IDialogService dialogs)
        {
            _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

            Contacts = new ObservableCollection<Contact>();
            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {

            if (Contacts.Any(c => Normalize(c.Phone) == Normalize(Phone)))
            {
                _dialogs.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }

            try
            {
                var contact = new Contact(Name, Phone); 
                Contacts.Add(contact);
                _dialogs.ShowInfo("Контакт успешно добавлен.");
                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException ex)
            {
                _dialogs.ShowError(ex.Message);
            }
        }

        private bool CanAddContact() =>
            !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);

        private void DeleteContact(Contact? contact)
        {
            if (contact is null) return;

            if (!_dialogs.ShowConfirmation($"Удалить контакт «{contact.Name}»?"))
                return;

            Contacts.Remove(contact);
        }

        private bool CanDeleteContact(Contact? contact) => contact != null;

        private static string Normalize(string? phone) =>
            new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());
    }
}

