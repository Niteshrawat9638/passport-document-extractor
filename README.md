# Passport Document Extractor

A comprehensive .NET web application for extracting passport details using Google Vision API and comparing them with travel documents (e-tickets, visas, insurance documents).

## Features

### 1. Passport Master Sheet
- Bulk passport image upload
- Automatic text extraction using Google Vision API
- Extract comprehensive details:
  - Full Name, Date of Birth, Gender
  - Passport Number, Issue/Expiry Dates
  - Parents' Names, Spouse Name
  - Complete Address
- Manual correction interface with image preview
- Project-based organization
- Master record creation for comparison

### 2. Document Comparison Module
- E-Ticket details extraction
- Visa information extraction
- Insurance document processing
- Automatic data extraction in standardized format
- Side-by-side comparison with passport master
- Discrepancy detection and highlighting
- Severity-based reporting (Low, Medium, High)

## Technology Stack

- **Framework**: ASP.NET Core 7.0
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **OCR**: Google Cloud Vision API
- **Frontend**: Razor Pages, Bootstrap 5
- **API**: RESTful Web API

## Setup Instructions

### Prerequisites
- .NET 7.0 SDK or higher
- SQL Server (LocalDB or full version)
- Google Cloud Project with Vision API enabled
- Google Service Account JSON credentials file

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/Niteshrawat9638/passport-document-extractor.git
   cd passport-document-extractor
   ```

2. **Configure Google Vision API**
   - Create a Google Cloud Project
   - Enable Google Vision API
   - Create a Service Account and download JSON key
   - Place the JSON file in `wwwroot/google-credentials.json`
   - Update `appsettings.json` with your Project ID

3. **Update Database Connection**
   - Modify `appsettings.json` with your SQL Server connection string
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=PassportDocumentExtractor;Trusted_Connection=true;"
   }
   ```

4. **Install Dependencies**
   ```bash
   dotnet restore
   ```

5. **Create Database**
   ```bash
   dotnet ef database update
   ```

6. **Run the Application**
   ```bash
   dotnet run
   ```

7. **Access the Application**
   - Open browser: `https://localhost:5001`

## Project Structure

```
passport-document-extractor/
├── Models/
│   ├── PassportMaster.cs
│   └── PassengerDocument.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Services/
│   ├── IGoogleVisionService.cs
│   ├── GoogleVisionService.cs
│   ├── IDocumentExtractionService.cs
│   ├── DocumentExtractionService.cs
│   ├── IComparisonService.cs
│   └── ComparisonService.cs
├── Controllers/
│   └── PassportController.cs
├── Pages/
│   ├── Index.cshtml
│   ├── Shared/_Layout.cshtml
│   └── Passport/
│       ├── ExtractPassport.cshtml
│       └── CompareDocuments.cshtml
└── wwwroot/
    ├── css/
    ├── js/
    └── uploads/
```

## API Endpoints

### Passport Operations
- `POST /api/passport/extract-passport` - Extract passport details
- `GET /api/passport/passport/{id}` - Get passport details
- `POST /api/passport/update-passport/{id}` - Update passport details

### Passenger Documents
- `POST /api/passport/extract-passenger-document` - Extract passenger document

### Comparison
- `GET /api/passport/compare/{passportMasterId}` - Compare all documents

## Database Schema

### PassportMaster Table
- Id (Primary Key)
- ProjectName
- PassportNumber
- FirstName, MiddleName, LastName
- DateOfBirth, Gender, Nationality
- IssueDate, ExpiryDate
- FatherName, MotherName, SpouseName
- Address, City, State, Country, PostalCode
- PassportImagePath
- OcrJsonData
- CreatedDate, UpdatedDate

### PassengerDocument Table
- Id (Primary Key)
- PassportMasterId (Foreign Key)
- DocumentType (E-Ticket/Visa/Insurance)
- FirstName, MiddleName, LastName
- DocumentNumber
- IssueDate, ExpiryDate
- DocumentImagePath
- ExtractedData
- HasDiscrepancy, DiscrepancyNotes
- CreatedDate, UpdatedDate

## Error Handling

The application includes comprehensive error handling:
- File upload validation
- Google Vision API error handling
- Database operation error handling
- User-friendly error messages

## Future Enhancements

- [ ] Batch processing with progress tracking
- [ ] Export reports to Excel/PDF
- [ ] User authentication and authorization
- [ ] Role-based access control
- [ ] Advanced search and filtering
- [ ] Audit logging
- [ ] Email notifications
- [ ] Machine learning for improved extraction accuracy

## License

MIT License - See LICENSE file for details

## Support

For issues or feature requests, please create an issue in the GitHub repository.
