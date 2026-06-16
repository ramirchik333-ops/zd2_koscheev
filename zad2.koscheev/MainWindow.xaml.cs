using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Windows.Input;

namespace zad2.koscheev
{
    public partial class MainWindow : Window
    {
        private PhoneBook _phoneBook = new PhoneBook(); // Телефонная книга
        private string _currentFile = ""; // Текущий файл

        // Конструктор
        public MainWindow()
        {
            InitializeComponent();
            LoadDefaultFile(); // Загружаем файл по умолчанию
            RefreshList(); // Показываем контакты
        }

        // Класс для отображения в списке
        private class DisplayContact
        {
            public Contact Contact { get; set; } // Сам контакт
            public string DisplayText // Текст для показа
            {
                get { return Contact.Name + " - " + Contact.Phone; }
            }
        }

        // Загрузить файл по умолчанию
        private void LoadDefaultFile()
        {
            try
            {
                string defaultFile = "contacts.csv";

                if (File.Exists(defaultFile))
                {
                    _currentFile = defaultFile;
                    PhoneBookLoader.Load(_phoneBook, defaultFile);
                    StatusText.Text = "Загружено из " + defaultFile;
                }
                else
                {
                    StatusText.Text = "Файл contacts.csv не найден";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка: " + ex.Message;
            }
        }

        // Загрузить из файла (меню)
        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите CSV файл";
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _currentFile = dialog.FileName;
                    PhoneBookLoader.Load(_phoneBook, _currentFile);
                    RefreshList();
                    StatusText.Text = "Загружено из " + Path.GetFileName(_currentFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        // Сохранить в файл (меню)
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Сохранить как";
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (_currentFile != "")
                dialog.FileName = _currentFile;
            else
                dialog.FileName = "contacts.csv";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PhoneBookLoader.Save(_phoneBook, dialog.FileName);
                    _currentFile = dialog.FileName;
                    MessageBox.Show("Сохранено успешно!");
                    StatusText.Text = "Сохранено в " + Path.GetFileName(_currentFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        // Добавить контакт (кнопка)
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();

            // Проверка на пустые поля
            if (name == "" || phone == "")
            {
                MessageBox.Show("Заполните имя и телефон!");
                return;
            }

            // Пытаемся добавить
            if (_phoneBook.AC(name, phone))
            {
                // Очищаем поля
                NameBox.Text = "";
                PhoneBox.Text = "";

                RefreshList(); // Обновляем список
                StatusText.Text = "Добавлен: " + name;
                NameBox.Focus(); // Курсор на имя
            }
            else
            {
                MessageBox.Show("Такой контакт уже существует!");
            }
        }

        // Удалить контакт (кнопка ✕)
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // Получаем кнопку и контакт
            Button button = sender as Button;
            Contact contact = button.Tag as Contact;

            if (contact != null)
            {
                // Спрашиваем подтверждение
                MessageBoxResult result = MessageBox.Show(
                    "Удалить контакт " + contact.Name + "?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    _phoneBook.RC(contact);
                    RefreshList();
                    StatusText.Text = "Удален: " + contact.Name;
                }
            }
        }

        // Двойной клик по контакту (редактирование)
        private void ContactsList_MouseDoubleClick(object sender,MouseButtonEventArgs e)
        {
            if (ContactsList.SelectedItem != null)
            {
                DisplayContact selected = ContactsList.SelectedItem as DisplayContact;

                if (selected != null)
                {
                    Contact contact = selected.Contact;
                    NameBox.Text = contact.Name;
                    PhoneBox.Text = contact.Phone;
                    StatusText.Text = "Редактирование: " + contact.Name;
                }
            }
        }

        // Поиск при вводе текста
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.Trim();

            if (query == "")
            {
                RefreshList(); // Если пусто - показываем всё
                return;
            }

            // Ищем и показываем результаты
            List<Contact> results = _phoneBook.FBN(query);
            UpdateList(results);
            StatusText.Text = "Найдено: " + results.Count;
        }

        // Очистить поиск
        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            RefreshList();
        }

        // Показать все (меню)
        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            RefreshList();
        }

        // Обновить список (все контакты)
        private void RefreshList()
        {
            List<Contact> allContacts = _phoneBook.GAL();
            UpdateList(allContacts);
            StatusText.Text = "Всего: " + _phoneBook.Count;
        }

        // Обновить список с переданными контактами
        private void UpdateList(List<Contact> contacts)
        {
            ContactsList.Items.Clear();

            // Добавляем каждый контакт в список
            foreach (Contact c in contacts)
            {
                DisplayContact item = new DisplayContact();
                item.Contact = c;
                ContactsList.Items.Add(item);
            }

            // Обновляем счётчик
            CountText.Text = "Контактов: " + contacts.Count;
        }

        // Выход (меню)
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
