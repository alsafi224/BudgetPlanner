# Projektförklaring (NewsReaderApp)

Här är en komplett genomgång av hela projektet, fil för fil, med förklaringar av koden.

---

## 🏗️ 1. Appens Huvudstruktur & Konfiguration

Här startar appen och allt ställs in.

### `MauiProgram.cs`
Detta är startpunkten för .NET MAUI-appen.
*   **`CreateMauiApp()`**: Metoden som bygger hela appen.
*   **`Dependency Injection (DI)`**: Här registrerar vi alla våra delar så de kan "prata" med varandra utan att vi behöver skapa dem manuellt med `new` hela tiden.
    *   `builder.Services.AddSingleton<GuardianApiService>()`: Skapar en enda instans av vår nyhetstjänst som lever så länge appen lever.
    *   `builder.Services.AddTransient<...>()`: Skapar ny instans varje gång vi behöver den (för ViewModels och sidor).

### `App.xaml.cs`
Själva "appen" som objekt.
*   **`CreateWindow`**: Skapar appens huvudfönster och sätter `AppShell` som startskärm.

### `AppShell.xaml.cs`
Hanterar appens skal (menyer och navigering).
*   **`Routing.RegisterRoute(...)`**: Vi registrerar rutten till `NewsDetailPage` så att vi kan navigera till den från listan via kod (tex `GoToAsync(nameof(NewsDetailPage))`).

---

## 📦 2. Modeller (`Models/`)

Dataobjekt som representerar informationen vi använder.

### `GuardianResponse.cs` (Innehåller `Article` klassen)
Dessa klasser är gjorda för att matcha JSON-svaret från The Guardian API.
*   **`GuardianResponse`**: "Roten" i svaret. Innehåller ett `ResponseData`-objekt.
*   **`ResponseData`**: Innehåller själva listan med resultat (`Results`).
*   **`Article`**: Den viktigaste klassen. Representerar en nyhetsartikel.
    *   `WebTitle`: Rubriken.
    *   `WebUrl`: Länk till hela artikeln.
    *   `ThumbnailImage`: En hjälp-egenskap som hämtar bilden från `Fields`. Om bilden saknas visas en platshållare.
    *   `PublishedDate`: Omvandlar `WebPublicationDate` (som är en sträng) till en riktig `DateTime` så vi kan formatera den snyggt.

---

## 🌐 3. Tjänster (`Services/`)

Hanterar datatrafik och logik mot omvärlden.

### `GuardianApiService.cs`
Ansvarar för att hämta nyheter från The Guardian.
*   **`HttpClient`**: Verktyget som pratar med internet.
*   **`GetNewsAsync(...)`**:
    1.  Bygger ihop URL:en med din API-nyckel och ev. sökord.
    2.  Anropar API:et: `_httpClient.GetFromJsonAsync`.
    3.  Returnerar en lista med artiklar. Om det blir fel (t.ex. inget internet) fångar den felet och returnerar en tom lista så appen inte kraschar.

---

## 🧠 4. ViewModels (`ViewModels/`)

Bryggan mellan data (Models) och utseende (Views).

### `BaseViewModel.cs`
Grundklassen som minskar kodupprepning.
*   **`ObservableObject`**: Gör att UI:t uppdateras automatiskt vid ändringar.
*   **`IsBusy` / `IsNotBusy`**: Håller reda på om appen laddar något (visar snurran).
*   **`Title`**: Sidans rubrik.

### `NewsListViewModel.cs`
Hanterar logiken för listan av nyheter.
*   **`Articles`**: En `ObservableCollection`. När vi lägger till artiklar här dyker de upp på skärmen direkt.
*   **`Categories`**: En lista med kategorier (All, Sport, Technology, Business, World, Science, Culture) som används för filtrering.
*   **`LoadNewsAsync`**: Anropar `GuardianApiService` och fyller `Articles`-listan. Kallas automatiskt när kategori ändras.
*   **`SearchQuery`**: Binder till sökfältet. Innehåller texten användaren skriver.
*   **`SelectedCategory`**: Håller reda på vald kategori. När användaren väljer en kategori uppdateras nyhetslistan automatiskt.
*   **`GoToDetailsAsync`**: Navigerar till detaljsidan med WebView för att visa hela artikeln.

### `NewsDetailViewModel.cs`
Hanterar logiken för detaljsidan (nu mycket enklare).
*   **`[QueryProperty]`**: Tar emot den valda artikeln från listan när man navigerar.
*   **`Article`**: Den artikel som ska visas i WebView.

---

## 📱 5. Vyer (`Views/`)

Det användaren ser på skärmen (XAML + kod-bakom).

### `NewsListPage.xaml` & `.cs`
Listan med nyheter - modern och ren design.
*   **Sökfält**: Ett modernt vitt sökfält med rundade hörn och subtil skugga.
*   **Kategori-filter**: En `CollectionView` som visar kategorier horisontellt. Varje kategori är en vit rektangulär knapp som blir grå när den är vald.
*   **`CollectionView`**: En effektiv lista som visar alla artiklar.
*   **`RefreshView`**: Tillåter "dra-för-att-ladda-om".
*   **`DataTemplates`**: Bestämmer hur varje "kort" i listan ser ut (bild till vänster, text till höger).
*   **Design**: Använder `Grid`, `Border` och `StackLayout` för att skapa en modern, minimalistisk layout med vit bakgrund, subtila skuggor och rena linjer.

### `NewsDetailPage.xaml` & `.cs`
Detaljvyn för en artikel - **maximal enkelhet, direkt till innehållet**.
*   **`WebView`**: Tar upp hela skärmen och visar den fullständiga artikeln direkt från The Guardian, **ingen mellanliggande sida**.
*   **Tillbaka-knapp**: En enkel "← Back" knapp i övre vänstra hörnet för att återgå till listan.
*   **Inget extra**: Ingen hero-bild, ingen sammanfattning, ingen "Read Full Article"-knapp. Användaren ser direkt hela artikeln från The Guardian inom appen.
*   **Navigation**: När användaren klickar på en nyhetskort öppnas omedelbart WebView med hela artikeln.

---

## 🎨 6. Design & Stil

Appen har en modern, professionell och minimalistisk design:
*   **Färgschema**: Subtila grå nyanser (#FAFBFC → #F4F5F7 för bakgrund, #F0F0F0 för kategori-området, vita kort med #FFFFFF).
*   **Typsnitt**: OpenSans för allmän text, OpenSansSemibold för rubriker.
*   **Skuggor**: Subtila professionella skuggor (black med 12% opacity) för djup.
*   **Layout**: Rena linjer, moderna rundade hörn (border radius 8-16px), lagom spacing.
*   **Kategoriknappar**: Vita rektangulära knappar som blir grå (#1F2937) när de är valda.

---

Detta täcker hela kodbasen! Varje fil har ett specifikt syfte, och tillsammans bygger de upp hela nyhetsflödet med fokus på enkelhet och direkt innehåll.
