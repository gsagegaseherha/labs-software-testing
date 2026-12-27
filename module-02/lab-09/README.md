# Лабораторна робота № 9

**Integration tests**

[Усі лабораторні роботи](../../README.md) · [Звіт PDF](report.pdf) · [Рішення Visual Studio](code/Lab%209.slnx)

## Інтеграція TimeService та GreetingService

Перевірка взаємодії сервісів і часових меж. Початок у звіті на с. 1.

[Код завдання 1](code/Task%201/)

## Інтеграція з PostgreSQL

Перевірка UserRepository з EF Core на тимчасовій базі даних. Початок у звіті на с. 3.

[Код завдання 2](code/Task%202/)

## Перевірка потоку даних між шарами

Тестування ASP.NET Core API через WebApplicationFactory з тимчасовою базою PostgreSQL. Початок у звіті на с. 8.

[Код завдання 3](code/Task%203/)

## Запуск тестів

Потрібен .NET 11 SDK. Відкрийте рішення в Visual Studio та запустіть тести в Test Explorer або виконайте команду з папки `code`.

Для завдань 2 і 3 також потрібен локальний PostgreSQL на порту 5432. Тести використовують роль `postgres` для створення та видалення тимчасових баз. Якщо сервер вимагає пароль, задайте його локально через `PGPASSFILE` або стандартний файл паролів PostgreSQL.

```powershell
dotnet test "Lab 9.slnx"
```
