# Домашнее задание: Паттерн **Адаптер** — Интеграция платёжных систем

## Курс: Шаблоны проектирования приложений  
**Модуль 08: Структурные паттерны — Адаптер**

---

## Цель
Изучить **паттерн "Адаптер"** для **преобразования интерфейсов** несовместимых классов,  
чтобы они могли **взаимодействовать в одном приложении** через **единый интерфейс**.

---

## Задача
Разработать **систему управления оплатой заказов** в интернет-магазине.  
Магазин использует **несколько платёжных систем** с **разными API**.  
**Решение**: создать **адаптеры**, чтобы все системы работали через **`IPaymentProcessor`**.

---

## Требования

| Компонент | Описание |
|---------|--------|
| `IPaymentProcessor` | `ProcessPayment(double)`, `RefundPayment(double)` |
| `InternalPaymentProcessor` | Внутренняя система — уже работает |
| `ExternalPaymentSystemA` | `MakePayment()`, `MakeRefund()` |
| `ExternalPaymentSystemB` | `SendPayment()`, `ProcessRefund()` |
| `PaymentAdapterA` | Адаптер для `ExternalPaymentSystemA` |
| `PaymentAdapterB` | Адаптер для `ExternalPaymentSystemB` |

> **Все процессоры — через один интерфейс**

---

## Структура реализации

```csharp
IPaymentProcessor processor = new PaymentAdapterA(new ExternalPaymentSystemA());
processor.ProcessPayment(1000);
processor.RefundPayment(500);