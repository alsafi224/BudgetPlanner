# ?? Budget Planner - Presentation
## Personlig Budgetplaneringsapplikation

**Utvecklad med:** .NET 9 & WPF  
**Arkitektur:** MVVM (Model-View-ViewModel)  
**Databas:** Entity Framework Core + SQL Server LocalDB

---

## ?? Innehållsförteckning

1. Projektöversikt
2. Huvudfunktioner
3. Teknisk Arkitektur
4. Databasdesign
5. Demonstration av funktioner
6. Kodhöjdpunkter
7. Utmaningar & Lösningar
8. Framtida Förbättringar

---

## ?? Projektöversikt

### Syfte
En desktop-applikation för att hjälpa användare att:
- Planera sin personliga ekonomi
- Hantera inkomster och utgifter
- Få prognoser baserat på återkommande kostnader
- Beräkna påverkan av frånvaro (sjukdom/VAB)

### Målgrupp
Privatpersoner som vill ha bättre kontroll över sin ekonomi och budgetplanering

---

## ? Huvudfunktioner

### 1. **Översikt (Dashboard)**
- Visar aktuell månadsbalans
- Visar beräknad månadslön
- Prognostiserar nästa månads budget
- Baserat på återkommande transaktioner

### 2. **Transaktionshantering**
- Lägg till inkomster och utgifter
- Kategorisera transaktioner (11 fördefinierade kategorier)
- Markera som återkommande (månadsvis eller årlig)
- Ta bort transaktioner
- Filtrering per månad

### 3. **Frånvarohantering**
- Registrera sjukdagar och VAB
- Automatisk beräkning av ekonomisk påverkan
- Kompensation beräknas med 80% ersättning
- VAB-tak på 410,000 kr årslön respekteras
- Historik över all frånvaro

### 4. **Inställningar**
- Konfigurera årslön
- Ange årsarbetstid (timmar)
- Används för alla beräkningar i systemet

---

## ??? Teknisk Arkitektur - MVVM

```
???????????????????????????????????????????????????
?                   VIEW (XAML)                    ?
?  MainWindow, DashboardView, TransactionsView    ?
???????????????????????????????????????????????????
                 ? Data Binding
                 ?
???????????????????????????????????????????????????
?              VIEWMODEL (C#)                      ?
?  MainViewModel, DashboardViewModel, etc.        ?
?  • Properties för UI                            ?
?  • Commands för användaråtgärder                ?
?  • Affärslogik                                  ?
???????????????????????????????????????????????????
                 ? Anropar
                 ?
???????????????????????????????????????????????????
?              SERVICES (C#)                       ?
?  BudgetService, SalaryCalculator, etc.          ?
?  • Databasoperationer                           ?
?  • Beräkningar                                  ?
???????????????????????????????????????????????????
                 ? Entity Framework
                 ?
???????????????????????????????????????????????????
?           MODEL + DATABASE                       ?
?  Transaction, Category, AbsenceRecord           ?
?  SQL Server LocalDB                             ?
???????????????????????????????????????????????????
```

---

## ??? Databasdesign

### **Tabeller:**

#### `Transactions`
- Id, Description, Amount, Date
- Type (Income/Expense)
- CategoryId (FK)
- IsRecurring, Frequency
- RecurringInstanceMonth (för årliga)

#### `Categories`
- Id, Name, Type
- 11 fördefinierade: Lön, Mat, Hus & drift, Transport, etc.

#### `AbsenceRecords`
- Id, Date, Type (Sick/VAB)

#### `Settings`
- Id, YearlyIncome, YearlyWorkHours

---

## ?? Teknologier & Mönster

### **Frontend**
- **WPF (Windows Presentation Foundation)**
  - XAML för UI-design
  - Data Binding för automatisk UI-uppdatering
  - Commands för användarinteraktion

### **Backend**
- **.NET 9** - Senaste versionen av .NET
- **Entity Framework Core** - ORM för databasåtkomst
- **MVVM-mönster** - Separation of Concerns
- **Dependency Injection** - Loose coupling mellan komponenter

### **Design Patterns**
- **MVVM** - Arkitekturmönster
- **Repository Pattern** - Via BudgetService
- **Command Pattern** - RelayCommand för UI-kommandon
- **Observer Pattern** - INotifyPropertyChanged för databinding

---

## ?? Kodhöjdpunkter

### 1. **Prognosberäkning**
```csharp
public async Task<decimal> CalculateForecastAsync(int year, int month)
{
    // Hämta återkommande transaktioner
    var distinctRecurring = allRecurring
        .GroupBy(t => t.Description.ToLower().Trim())
        .Select(g => g.OrderByDescending(t => t.Date).First());
    
    // Beräkna totalt för månaden
    foreach (var t in distinctRecurring)
    {
        if (t.Frequency == RecurringFrequency.Monthly)
            include = true;
        else if (t.Frequency == RecurringFrequency.Yearly 
                 && t.RecurringInstanceMonth == month)
            include = true;
    }
    // + Engångstransaktioner för månaden
}
```

### 2. **Frånvaroberäkning med VAB-tak**
```csharp
public (decimal Deduction, decimal Compensation) 
    CalculateAbsenceEffect(AbsenceRecord absence, 
                          decimal yearlyIncome, 
                          int yearlyHours)
{
    decimal hourlyRate = yearlyIncome / yearlyHours;
    decimal deduction = hourlyRate * 8; // 8-timmars dag
    
    // VAB-tak på 410,000 kr
    if (absence.Type == AbsenceType.VAB 
        && yearlyIncome > VABCap)
    {
        compensationBase = (VABCap / yearlyHours) * 8;
    }
    
    // 80% ersättning
    return (deduction, compensationBase * 0.8m);
}
```

### 3. **Data Binding & Commands**
```csharp
// ViewModel
public ICommand AddTransactionCommand { get; }

public TransactionsViewModel(BudgetService budgetService)
{
    AddTransactionCommand = new RelayCommand(
        async _ => await AddTransaction()
    );
}

// XAML
<Button Command="{Binding AddTransactionCommand}" 
        Content="Lägg till"/>
```

---

## ?? Demonstration - Användningsscenario

### **Scenario: Planera månadens budget**

1. **Steg 1: Konfigurera inställningar**
   - Gå till Inställningar
   - Ange årslön: 300,000 kr
   - Ange arbetstid: 2080 timmar/år

2. **Steg 2: Lägg till återkommande utgifter**
   - Gå till Transaktioner
   - Lägg till "Hyra" - 8000 kr - Månadsvis
   - Lägg till "Bilförsäkring" - 4500 kr - Årlig (Februari)
   - Lägg till "Netflix" - 149 kr - Månadsvis

3. **Steg 3: Kontrollera prognos**
   - Gå till Översikt
   - Se månadslön: 25,000 kr
   - Se prognos för nästa månad
   - Balans beräknas automatiskt

4. **Steg 4: Registrera frånvaro**
   - Gå till Frånvaro
   - Registrera sjukdag
   - Se direkt ekonomisk påverkan
   - Avdrag visas och ersättning (80%)

---

## ?? Utmaningar & Lösningar

### **Utmaning 1: Prognosberäkning**
**Problem:** Hur hantera återkommande transaktioner och undvika dubbletter?

**Lösning:** 
- Gruppera återkommande transaktioner per beskrivning
- Ta senaste versionen av varje unik transaktion
- Separera månadsvis och årliga återkommande

### **Utmaning 2: MVVM-navigation**
**Problem:** Hur byta mellan olika vyer utan tight coupling?

**Lösning:**
- MainViewModel håller `CurrentViewModel`
- DataTemplates i App.xaml mappar ViewModel ? View
- Dependency Injection för att skapa ViewModels

### **Utmaning 3: Asynkrona operationer i UI**
**Problem:** UI fryser vid databasanrop

**Lösning:**
- Async/await i alla service-metoder
- `Task<T>` för alla databasoperationer
- Commands med async-stöd via RelayCommand

---

## ?? Framtida Förbättringar

### **Kort sikt:**
- ? Export till Excel/PDF
- ? Diagram och grafer för utgifter
- ? Budget-varningar (överskridande)
- ? Flera användarprofiler

### **Lång sikt:**
- ? Cloud-synkronisering (Azure)
- ? Mobilapp (MAUI)
- ? Import från bankfiler
- ? AI-baserade budgetförslag
- ? Kvittoskanning med OCR

---

## ?? Projektstatistik

- **Kodrad:** ~1,500+ rader C# + XAML
- **Klasser:** 20+ klasser
- **ViewModels:** 5 st
- **Services:** 3 st
- **Database-tabeller:** 4 st
- **Utvecklingstid:** [Ange din tid här]

---

## ?? Lärdomar

### **Tekniska färdigheter:**
- Fördjupad förståelse för MVVM-mönstret
- Entity Framework migrations och seed-data
- Dependency Injection i .NET
- Asynkron programmering med async/await
- WPF Data Binding och Commands

### **Problemlösning:**
- Hantering av komplex affärslogik (prognoser, frånvaroberäkningar)
- Databas-design för återkommande transaktioner
- User Experience - tydlig och intuitiv navigation

---

## ?? Sammanfattning

### **Vad har uppnåtts:**
? Funktionell budgetplaneringsapplikation  
? Professionell MVVM-arkitektur  
? Databas-integrering med EF Core  
? Avancerade beräkningar (prognoser, frånvaro)  
? Användarvänligt gränssnitt  

### **Nyckelteknologier:**
- .NET 9, WPF, Entity Framework Core
- MVVM, Dependency Injection
- SQL Server LocalDB
- Async/await

---

## ?? Frågor?

**Kontakt:**  
[Ditt namn]  
[Din email]

**GitHub:** [Repository-länk om tillämpligt]

---

## ?? Skärmdumpar

### Översikt (Dashboard)
```
???????????????????????????????????????????????????
? Budget Planner                                  ?
???????????????????????????????????????????????????
? ??????????????? ??????????????? ?????????????? ?
? ?   Balans    ? ?  Månadslön  ? ?  Prognos   ? ?
? ?  25,000 kr  ? ?  25,000 kr  ? ? Mars 2024  ? ?
? ?             ? ?             ? ?  16,851 kr ? ?
? ??????????????? ??????????????? ?????????????? ?
???????????????????????????????????????????????????
```

### Transaktioner
```
???????????????????????????????????????????????????
? Beskrivning ? Kategori ? Belopp   ? Återkommande ?
????????????????????????????????????????????????????
? Hyra        ? Hus      ? 8000 kr  ? Månadsvis    ?
? Mat         ? Mat      ? 3500 kr  ? Månadsvis    ?
? Netflix     ? Streaming?  149 kr  ? Månadsvis    ?
???????????????????????????????????????????????????
```

---

## ?? Slutsats

Budget Planner demonstrerar:
- **Teknisk kompetens** i modern .NET-utveckling
- **Arkitektonisk förståelse** genom MVVM-implementering
- **Problemlösningsförmåga** i komplex affärslogik
- **Användarfokus** med intuitiv design

En robust grund för framtida vidareutveckling och skalning.

---

**Tack för er uppmärksamhet!** ??
