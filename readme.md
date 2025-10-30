# Лабораторная работа 8: Паттерны **Декоратор** и **Адаптер**

## Содержание

| Задача                                        | Паттерн       | Папка                               |
| --------------------------------------------- | ------------- | ----------------------------------- |
| **Task1** — Кафе: добавление ингредиентов     | **Декоратор** | [`Task1/`](./lab-work-adp-8/Task1/) |
| **Task2** — Платёжные системы: интеграция API | **Адаптер**   | [`Task2/`](./lab-work-adp-8/Task2/) |

---

## Структура

```powershell
C:.
│   lab-work-adp-8.sln
│   readme.md
│
└───lab-work-adp-8
    │   lab-work-adp-8.csproj
    │   Program.cs
    │
    ├───bin
    │   └───Debug
    │       └───net8.0
    ├───obj
    │   │   lab-work-adp-8.csproj.nuget.dgspec.json
    │   │   lab-work-adp-8.csproj.nuget.g.props
    │   │   lab-work-adp-8.csproj.nuget.g.targets
    │   │   project.assets.json
    │   │   project.nuget.cache
    │   │
    │   └───Debug
    │       └───net8.0
    │           │   .NETCoreApp,Version=v8.0.AssemblyAttributes.cs
    │           │   lab-work-adp-8.AssemblyInfo.cs
    │           │   lab-work-adp-8.AssemblyInfoInputs.cache
    │           │   lab-work-adp-8.assets.cache
    │           │   lab-work-adp-8.GeneratedMSBuildEditorConfig.editorconfig
    │           │   lab-work-adp-8.GlobalUsings.g.cs
    │           │
    │           ├───ref
    │           └───refint
    ├───Task1
    │   │   Coffee.cs
    │   │   IBeverage.cs
    │   │   readme.md
    │   │
    │   └───decorators
    │           BeverageDecorator.cs
    │           ChocolateDecorator.cs
    │           CinnamonDecorator.cs
    │           MilkDecorator.cs
    │           SugarDecorator.cs
    │           VanillaDecorator.cs
    │
    └───Task2
            ExternalPaymentSystemA.cs
            ExternalPaymentSystemB.cs
            InternalPaymentProcessor.cs
            IPaymentProcessor.cs
            PaymentAdapterA.cs
            PaymentAdapterB.cs
            readme.md

```

[`Program.cs`](./lab-work-adp-8/Program.cs) — запуск тестов
