## Reflektion

### Varför är detta överlagring?
Det är metodöverlagring eftersom vi har flera metoder med **samma namn** (`FormatName`), men de skiljer sig åt genom sina **parameterlistor** (olika antal eller olika datatyper av parametrar).  
C# avgör automatiskt vilken metod som ska köras beroende på hur du anropar den.

### Hur gör detta koden lättare att läsa & återanvända?
- Vi slipper skapa många olika metodnamn som `FormatName2`, `FormatNameWithMiddle`, `FormatNameUppercase`.  
- Alla metoder heter istället `FormatName`, vilket gör koden mer naturlig och lätt att förstå.  
- Parametrarna bestämmer vilken variant som används, vilket gör koden **flexibel** och **enkel att återanvända**.
