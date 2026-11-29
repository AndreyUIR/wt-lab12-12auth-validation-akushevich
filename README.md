# WT-12. Авторизация и валидация в Razor Pages (PostgreSQL)

Лабораторная работа № 12 по дисциплине «Web-технологии».

**Автор:** Акушевич Андрей Сергеевич, группа УИР-1

## Описание

Веб-приложение на ASP.NET Core Razor Pages для учёта банковских счетов.
Данные хранятся в PostgreSQL (Entity Framework Core, Code First).
Реализованы вход по логину и паролю (Session), защищённая страница
личного кабинета, выход и серверная валидация формы входа.

Архитектура:

```
Razor Pages → Авторизация (Session) → Валидация → EF Core → PostgreSQL
```

## Возможности

- CRUD банковских счетов и поиск;
- форма входа с серверной и клиентской валидацией;
- Session: запоминает вошедшего пользователя;
- защищённая страница `/Profile` (доступна только после входа);
- выход из системы;
- запуск в Docker и публикация на Render.

## Страницы

| Адрес | Назначение | Доступ |
|---|---|---|
| `/` | главная | всем |
| `/Login` | вход | всем |
| `/Profile` | личный кабинет | только после входа |
| `/Accounts/Index` | список счетов и поиск | всем |
| `/Accounts/Create` | добавление счёта | всем |
| `/Accounts/Edit?id=1` | изменение счёта | всем |
| `/Accounts/Details?id=1` | подробности счёта | всем |

## Валидация формы входа

| Поле | Правила |
|---|---|
| Логин | обязательное, от 3 до 50 символов |
| Пароль | обязательное, от 4 до 100 символов |

Проверка выполняется на сервере до обращения к базе данных.

## Запуск

1. Установить PostgreSQL и создать базу `wt_lab12`.
2. Скопировать `appsettings.Development.example.json` в
   `appsettings.Development.json` и указать свой пароль.
3. Запустить приложение. Миграции применятся автоматически:

```bash
dotnet run
```

4. Создать тестового пользователя:

```sql
INSERT INTO "Users" ("Login", "Password") VALUES ('student', '1234');
```

Логин: `student`, пароль: `1234`.

## Запуск в Docker

Сборка образа (точка в конце обязательна):

```bash
docker build -t wt-lab12-12auth-validation-akushevich .
```

Запуск (нужна доступная база PostgreSQL):

```bash
docker run --rm -p 10000:10000 -e DATABASE_URL="postgresql://user:password@host:5432/database" -e DEMO_USER_LOGIN=student -e DEMO_USER_PASSWORD=1234 wt-lab12-12auth-validation-akushevich
```

Приложение будет доступно по адресу `http://localhost:10000`.
Вместо `host`, `user` и `password` подставьте параметры своей базы.

## Публикация на Render

Приложение публикуется на Render как Web Service (Docker) с базой
Render PostgreSQL. Структура базы создаётся миграциями при запуске.

## Переменные окружения

| Переменная | Назначение |
|---|---|
| `DATABASE_URL` | Internal Database URL базы PostgreSQL на Render |
| `DEMO_USER_LOGIN` | логин демо-пользователя (создаётся при запуске) |
| `DEMO_USER_PASSWORD` | пароль демо-пользователя |
| `PORT` | порт HTTP-сервера, задаётся платформой |

Значения переменных в репозитории не хранятся.

Особенность: Session хранится в памяти приложения, поэтому после
«засыпания» бесплатного сервиса нужно войти заново.

## Важно

Пароли хранятся в открытом виде **только в учебных целях**.
В реальном приложении используются хеширование паролей и
ASP.NET Core Identity.

## Ссылки

GitHub:
https://github.com/AndreyUIR/wt-lab12-12auth-validation-akushevich

Render:
https://wt-lab12-12auth-validation-akushevich.onrender.com/