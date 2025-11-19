using System.Collections.ObjectModel;
using System.Threading.Tasks;      // 👈 IMPORTANTE
using System.Windows.Input;
using maui_crud_app.Services;
using ContactModel = maui_crud_app.Models.DiegoFlores23020026;



namespace maui_crud_app.ViewModels
{
    public class DiegoFlores23020026VM : BindableObject
    {
        private readonly ContactDatabase _db;

        public ObservableCollection<ContactModel> Contacts { get; } = new();

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _phone;
        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        private ContactModel? _selectedContact;
        public ContactModel? SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged();

                if (_selectedContact != null)
                {
                    Name = _selectedContact.Name;
                    Email = _selectedContact.Email;
                    Phone = _selectedContact.Phone;
                }
            }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public DiegoFlores23020026VM(ContactDatabase db)
        {
            _db = db;

            LoadCommand = new Command(async () => await LoadAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            DeleteCommand = new Command(async () => await DeleteAsync());
            ClearCommand = new Command(ClearForm);

            Task.Run(async () => await LoadAsync());
        }

        private async Task LoadAsync()
        {
            Contacts.Clear();
            var items = await _db.GetContactsAsync();
            foreach (var item in items)
                Contacts.Add(item);
        }

        private bool IsValidForm() =>
            !string.IsNullOrWhiteSpace(Name);

        private async Task SaveAsync()
        {
            if (!IsValidForm())
                return;

            ContactModel contact;

            if (SelectedContact != null)
            {
                contact = SelectedContact;
                contact.Name = Name;
                contact.Email = Email;
                contact.Phone = Phone;
            }
            else
            {
                contact = new ContactModel
                {
                    Name = Name,
                    Email = Email,
                    Phone = Phone
                };
            }

            await _db.SaveContactAsync(contact);
            await LoadAsync();
            ClearForm();
        }

        private async Task DeleteAsync()
        {
            if (SelectedContact == null)
                return;

            await _db.DeleteContactAsync(SelectedContact);
            await LoadAsync();
            ClearForm();
        }

        private void ClearForm()
        {
            SelectedContact = null;
            Name = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
        }
    }
}
