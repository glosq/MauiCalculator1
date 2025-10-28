using System;
using System.Data;
using Microsoft.Maui.Controls;

namespace MauiCalculator1;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    // обработчик нажатия на обычные кнопки
    private void OnButtonClicked(object sender, EventArgs e)
    {
        // получение текста нажатой кнопки
        var button = sender as Button;
        string buttonText = button.Text;

        // добавляем символ к текущему выражению в поле ввода
        DisplayEntry.Text += buttonText;
    }

    // очистить всё
    private void OnClearAllClicked(object sender, EventArgs e)
    {
        DisplayEntry.Text = ""; // Очищаем поле ввода
    }

    // удалить один символ
    private void OnBackspaceClicked(object sender, EventArgs e)
    {
        string currentText = DisplayEntry.Text;
        if (!string.IsNullOrEmpty(currentText))
        {
            // удаляем последний символ
            DisplayEntry.Text = currentText.Substring(0, currentText.Length - 1);
        }
    }

    // вычисление выражения =
    private void OnEqualsClicked(object sender, EventArgs e)
    {
        string expression = DisplayEntry.Text;

        // проверка, не пустое ли выражение
        if (string.IsNullOrWhiteSpace(expression))
            return;

        try
        {
            // DataTable.Compute для вычисления математического выражения
            // поддерживает +, -, *, /, скобки и числа с точкой
            var result = new DataTable().Compute(expression, null);

            // преобразуем результат в строку и отображаем
            DisplayEntry.Text = result.ToString();
        }
        catch (Exception)
        {
            // если выражение некорректно показываем ошибку
            DisplayEntry.Text = "Ошибка";
        }
    }
}
