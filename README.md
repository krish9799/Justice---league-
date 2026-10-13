# Justice---league-
Justice League: Legal Aid and Justice Support Platform

## AI Document Review

Victim and Family accounts can open `/document-review` to review a PDF or UTF-8 text file (up to 10 MB). After the user gives consent, document content is sent over HTTPS to OpenAI; the provider may process or retain it under its own policies. The original document and generated review are encrypted with ASP.NET Core Data Protection and stored in the SQLite database, with access restricted to the submitting account. Users can delete saved records from their history. The generated explanation is general information, not legal advice, and important dates should be verified with a qualified local professional.

Configure the provider API key as an environment variable before starting the web app. Do not commit the key to source control.

Linux/macOS:

```sh
export DocumentReview__ApiKey="<provider-api-key>"
dotnet run --project JusticalLeagueWeb/JusticalLeagueWeb.csproj
```

PowerShell:

```powershell
$env:DocumentReview__ApiKey = "<provider-api-key>"
dotnet run --project JusticalLeagueWeb/JusticalLeagueWeb.csproj
```

Reviews are limited to three per account per hour. The app sends requests only to OpenAI's HTTPS Responses API with response storage disabled. The model defaults to `gpt-4o-mini`; override `DocumentReview:Model` in configuration if needed. The feature stays unavailable if no API key is configured.

The ASP.NET Core Data Protection key ring must remain available to decrypt saved records. For hosting, configure persistent, access-controlled key storage and back it up securely. Deleting a record removes it from the active database, but database backups may retain older copies. Demo accounts are seeded only in Development.

## Development Upload Fixtures

Generate five clearly fictional PDF samples into the ignored private directory `JusticalLeagueWeb/App_Data/TestDocuments`:

```sh
python3 -m pip install --user reportlab
python3 tools/create-fictional-test-documents.py
```

Use these PDFs through the normal authenticated forms. Victim/Family request attachments accept PDF/JPG/PNG up to 5 MB each (maximum 3 attachments). Lawyer enrollment uploads accept PDF/JPG/PNG up to 5 MB. The app checks file signatures and does not auto-approve a lawyer; an administrator must review the uploaded sample and explicitly select an outcome. Fixtures and uploaded files are kept out of `wwwroot` and ignored by Git.
