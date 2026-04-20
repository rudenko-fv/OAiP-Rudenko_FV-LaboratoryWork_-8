using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace Lab8_Variant26
{
    public partial class MainWindow : Window
    {
        LinkedList<string> textDeque = new LinkedList<string>();

        public MainWindow()
        {
            InitializeComponent();
            ShowHelp();
            UpdateDisplay();
        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string input = CommandTextBox.Text.Trim();
                HistoryBox.AppendText(">>> " + input + Environment.NewLine);

                if (input == "")
                {
                    HistoryBox.AppendText("Ошибка: пустая команда" + Environment.NewLine);
                }
                else if (input == "help")
                {
                    ShowHelp();
                }
                else
                {
                    string[] parts = input.Split(' ');
                    string command = parts[0];

                    if (command == "prepend")
                    {
                        if (parts.Length < 2)
                            HistoryBox.AppendText("Ошибка: укажите слово" + Environment.NewLine);
                        else
                        {
                            textDeque.AddFirst(parts[1]);
                            HistoryBox.AppendText("Добавлено в начало" + Environment.NewLine);
                        }
                    }
                    else if (command == "append")
                    {
                        if (parts.Length < 2)
                            HistoryBox.AppendText("Ошибка: укажите слово" + Environment.NewLine);
                        else
                        {
                            textDeque.AddLast(parts[1]);
                            HistoryBox.AppendText("Добавлено в конец" + Environment.NewLine);
                        }
                    }
                    else if (command == "remove_first")
                    {
                        if (textDeque.Count == 0)
                            HistoryBox.AppendText("Ошибка: список пуст" + Environment.NewLine);
                        else
                        {
                            textDeque.RemoveFirst();
                            HistoryBox.AppendText("Удалено первое слово" + Environment.NewLine);
                        }
                    }
                    else if (command == "remove_last")
                    {
                        if (textDeque.Count == 0)
                            HistoryBox.AppendText("Ошибка: список пуст" + Environment.NewLine);
                        else
                        {
                            textDeque.RemoveLast();
                            HistoryBox.AppendText("Удалено последнее слово" + Environment.NewLine);
                        }
                    }
                    else
                    {
                        HistoryBox.AppendText("Ошибка: неизвестная команда" + Environment.NewLine);
                    }
                }

                UpdateDisplay();
                CommandTextBox.Clear();
            }
        }

        private void ShowHelp()
        {
            HistoryBox.AppendText("Доступные команды:" + Environment.NewLine);
            HistoryBox.AppendText("  prepend <слово> — добавить в начало" + Environment.NewLine);
            HistoryBox.AppendText("  append <слово> — добавить в конец" + Environment.NewLine);
            HistoryBox.AppendText("  remove_first — удалить первое слово" + Environment.NewLine);
            HistoryBox.AppendText("  remove_last — удалить последнее слово" + Environment.NewLine);
            HistoryBox.AppendText("  help — показать эту справку" + Environment.NewLine);
            HistoryBox.AppendText("------------------------" + Environment.NewLine);
        }

        private void UpdateDisplay()
        {
            StateListBox.Items.Clear();
            foreach (string word in textDeque)
            {
                StateListBox.Items.Add(word);
            }
        }
    }
}