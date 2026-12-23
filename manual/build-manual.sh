#!/bin/sh
# Build the InfoFile instruction manual PDF from infofile-manual.html.
# Uses the newsletter WeasyPrint venv; recreate with:
#   python3 -m venv ~/workspace/.tools/newsvenv && ~/workspace/.tools/newsvenv/bin/pip install weasyprint
set -e
cd "$(dirname "$0")"
~/workspace/.tools/newsvenv/bin/python -m weasyprint infofile-manual.html infofile-manual.pdf
cp infofile-manual.pdf ~/workspace/your_files/infofile-manual.pdf
pdfinfo infofile-manual.pdf | grep -E 'Pages|Page size'
