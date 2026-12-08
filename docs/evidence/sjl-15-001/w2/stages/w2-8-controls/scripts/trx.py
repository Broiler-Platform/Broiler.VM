#!/usr/bin/env python3
# trx.py TRX: one line per test result of a VSTest .trx file, "<test name>\t<outcome>\t<message, newlines as spaces>",
# sorted by name. W2-8's part D checks read this rather than the console text, whose wording the SDK chooses (window 1's
# D check expected "Failed!" and this SDK printed "Test Run Failed.", answer 38a). DRAFT of 2026-12-07.
import sys
import xml.etree.ElementTree as ET

NS = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
rows = []
for result in ET.parse(sys.argv[1]).getroot().iter(NS + "UnitTestResult"):
    message = result.find(f"{NS}Output/{NS}ErrorInfo/{NS}Message")
    text = " ".join((message.text or "").split()) if message is not None else ""
    rows.append((result.get("testName", ""), result.get("outcome", ""), text))
for name, outcome, text in sorted(rows):
    print(f"{name}\t{outcome}\t{text}")
