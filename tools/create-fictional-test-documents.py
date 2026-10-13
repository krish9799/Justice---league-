from pathlib import Path

from reportlab.lib import colors
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import inch
from reportlab.platypus import Paragraph, SimpleDocTemplate, Spacer, Table, TableStyle


OUTPUT_DIRECTORY = Path(__file__).resolve().parents[1] / "JusticalLeagueWeb" / "App_Data" / "TestDocuments"
NOTICE = "FICTIONAL TEST DOCUMENT - NOT VALID FOR REAL-WORLD USE"

DOCUMENTS = {
    "01-fictional-family-assistance-request.pdf": (
        "Sample Family Assistance Request",
        [
            "Test case: JL-DEMO-1001",
            "Applicant: Mira Example (entirely fictional)",
            "Seeking assistance for: A fictional family member",
            "Topic: General family-law information",
            "Request: Please explain what questions a person could ask a qualified local legal-aid professional about a fictional family disagreement.",
            "Timing: No real deadline. This sample contains no real case facts.",
            "All names, events, places, and identifiers on this page are invented for software testing.",
        ],
    ),
    "02-fictional-supporting-evidence.pdf": (
        "Fictional Supporting Evidence Sample",
        [
            "Evidence label: JL-DEMO-EVIDENCE-01",
            "Fictional note: On 12 October 2026, character Rowan Sample received a made-up notice for a made-up community meeting.",
            "Fictional timeline: The practice scenario says the notice was read on 13 October 2026.",
            "There is no real sender, recipient, address, institution, event, or legal claim represented here.",
            "Purpose: Test PDF upload, text extraction, and general document explanation only.",
        ],
    ),
    "03-fictional-identity-sample.pdf": (
        "Fictional Identity Information Sample",
        [
            "This is a plain fictional information sheet, not an identity card or identity credential.",
            "Invented test name: Alex Example",
            "Invented test reference: TEST-PERSON-0007",
            "Invented test location: Example District, Fictional Region",
            "No photograph, seal, barcode, signature, government name, or credential layout is used.",
            "Never use this sample to identify a person or establish identity.",
        ],
    ),
    "04-fictional-lawyer-profile.pdf": (
        "Fictional Lawyer Profile Sample",
        [
            "Fictional applicant: Jordan Sample",
            "Invented test email: jordan.sample@example.com",
            "Practice area: Family law (fictional practice data)",
            "Experience: 4 fictional years",
            "Location: Sample City, Fictional Region",
            "Qualifications: Fictional test entry only; no real institution or credential is claimed.",
            "Use matching fictional values when filling the lawyer registration and profile form.",
        ],
    ),
    "05-fictional-lawyer-enrollment-sample.pdf": (
        "Fictional Lawyer Enrollment Review Sample",
        [
            "This page is a mock test attachment only. It is not an enrollment certificate, license, bar card, or professional credential.",
            "Applicant: Jordan Sample (fictional)",
            "Test reference: NOT-A-CREDENTIAL-JL-0005",
            "Invented reviewing body: Fictional Testing Group (does not exist)",
            "No real council, regulator, seal, signature, registration number, or degree is represented.",
            "Administrators must independently review the test submission. Uploading this file never grants verification.",
        ],
    ),
}


def create_pdf(destination: Path, title: str, lines: list[str]) -> None:
    styles = getSampleStyleSheet()
    notice_style = ParagraphStyle(
        "fictionalNotice",
        parent=styles["Heading2"],
        textColor=colors.HexColor("#a61b1b"),
        alignment=1,
        fontSize=13,
        leading=17,
        borderColor=colors.HexColor("#a61b1b"),
        borderWidth=1,
        borderPadding=10,
    )
    story = [
        Paragraph(NOTICE, notice_style),
        Spacer(1, 0.25 * inch),
        Paragraph(title, styles["Title"]),
        Spacer(1, 0.2 * inch),
    ]
    story.extend(Paragraph(line, styles["BodyText"]) for line in lines)
    story.append(Spacer(1, 0.2 * inch))
    story.append(Paragraph(NOTICE, notice_style))
    SimpleDocTemplate(str(destination), pagesize=letter, title=NOTICE).build(story)


def main() -> None:
    OUTPUT_DIRECTORY.mkdir(parents=True, exist_ok=True)
    for filename, (title, lines) in DOCUMENTS.items():
        destination = OUTPUT_DIRECTORY / filename
        if destination.exists():
            raise FileExistsError(f"Refusing to overwrite existing file: {destination}")
        create_pdf(destination, title, lines)
        print(destination)


if __name__ == "__main__":
    main()