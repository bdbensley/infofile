' InfoFile — Copyright (c) 2026 Brett Bensley and Mark Bensley.
' Dual-licensed under MIT and Apache-2.0; see LICENSE-MIT and
' LICENSE-APACHE.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

Namespace InfoFile

    ' Ready-made file templates. The definitions below are the
    ' canonical infofile-templates.txt, embedded verbatim (the same
    ' file also sits in this project folder, and the Gambas3 Linux
    ' version embeds the identical text), so both programs offer
    ' exactly the same templates and a file created from one opens,
    ' edits and reports the same in the other.
    '
    ' Format, one record per line, fields separated by | :
    '   TEMPLATE|name|description
    '   FIELD|name|label|type|x|y|width|required|default|
    '         validation|formula|indexed
    '         (x is a card column, 0 or 1; list-validation options
    '          are separated by ; here and stored as list:a|b|c)
    '   SAMPLE|v1|v2...   stored fields in order
    '   REPORT|name|title|fields|group|sort|totals
    '   END
    Public Class TemplateDef
        Public Property Name As String = ""
        Public Property Description As String = ""
        Public Property Fields As New List(Of FieldDef)
        Public Property Samples As New List(Of Dictionary(Of String, String))
        Public Property Reports As New List(Of KeyValuePair(Of String, ReportDef))
    End Class

    Public Module Templates

        ' Card column 1 starts this many character units in.
        Public Const ColumnWidth As Integer = 40

        Private _cache As List(Of TemplateDef) = Nothing

        Public Function All() As List(Of TemplateDef)
            If _cache Is Nothing Then _cache = Parse(EmbeddedText)
            Return _cache
        End Function

        Public Function Find(name As String) As TemplateDef
            For Each t In All()
                If t.Name.Equals(name,
                        StringComparison.OrdinalIgnoreCase) Then
                    Return t
                End If
            Next
            Return Nothing
        End Function

        Public Function Parse(text As String) As List(Of TemplateDef)
            Dim list As New List(Of TemplateDef)
            Dim current As TemplateDef = Nothing
            For Each rawLine In text.Split(
                    New String() {vbCrLf, vbLf, vbCr},
                    StringSplitOptions.None)
                Dim line = rawLine.TrimEnd()
                If line = "" OrElse line.StartsWith("#") Then Continue For
                Dim parts = line.Split("|"c)
                Select Case parts(0).Trim().ToUpperInvariant()
                    Case "TEMPLATE"
                        current = New TemplateDef With {
                            .Name = Part(parts, 1),
                            .Description = Part(parts, 2)}
                        list.Add(current)
                    Case "FIELD"
                        If current Is Nothing Then Continue For
                        Dim validation = Part(parts, 9)
                        If validation.StartsWith("list:",
                                StringComparison.OrdinalIgnoreCase) Then
                            validation = "list:" &
                                validation.Substring(5).Replace(";", "|")
                        End If
                        current.Fields.Add(New FieldDef With {
                            .Name = Part(parts, 1),
                            .Label = Part(parts, 2),
                            .Type = Part(parts, 3).ToLowerInvariant(),
                            .PosX = IntPart(parts, 4) * ColumnWidth,
                            .PosY = IntPart(parts, 5),
                            .Width = IntPart(parts, 6, 24),
                            .Required = Part(parts, 7) = "1",
                            .DefaultValue = Part(parts, 8),
                            .Validation = validation,
                            .Formula = Part(parts, 10),
                            .Indexed = Part(parts, 11) = "1",
                            .Seq = current.Fields.Count + 1})
                    Case "SAMPLE"
                        If current Is Nothing Then Continue For
                        Dim sample As New Dictionary(Of String, String)(
                            StringComparer.OrdinalIgnoreCase)
                        Dim stored As New List(Of FieldDef)
                        For Each f In current.Fields
                            If Not f.IsCalculated Then stored.Add(f)
                        Next
                        For i = 0 To stored.Count - 1
                            sample(stored(i).Name) = Part(parts, i + 1)
                        Next
                        current.Samples.Add(sample)
                    Case "REPORT"
                        If current Is Nothing Then Continue For
                        Dim def As New ReportDef With {
                            .Title = Part(parts, 2),
                            .GroupField = Part(parts, 4)}
                        For Each n In Part(parts, 3).Split(","c)
                            If n.Trim() <> "" Then def.Fields.Add(n.Trim())
                        Next
                        Dim sort = Part(parts, 5)
                        If sort <> "" Then
                            Dim sp = sort.Split(":"c)
                            def.SortField = sp(0).Trim()
                            def.SortDesc = sp.Length > 1 AndAlso
                                sp(1).Trim().Equals("desc",
                                    StringComparison.OrdinalIgnoreCase)
                        End If
                        For Each n In Part(parts, 6).Split(","c)
                            If n.Trim() <> "" Then def.Totals.Add(n.Trim())
                        Next
                        current.Reports.Add(
                            New KeyValuePair(Of String, ReportDef)(
                                Part(parts, 1), def))
                    Case "END"
                        current = Nothing
                End Select
            Next
            Return list
        End Function

        Private Function Part(parts As String(), index As Integer) As String
            If index < parts.Length Then Return parts(index).Trim()
            Return ""
        End Function

        Private Function IntPart(parts As String(), index As Integer,
                Optional fallback As Integer = 0) As Integer
            Dim n As Integer
            If Integer.TryParse(Part(parts, index), n) Then Return n
            Return fallback
        End Function

        ' ---- canonical definitions, verbatim -------------------------
        Public Const EmbeddedText As String =
            "# InfoFile templates v1 - canonical, identical in Gambas and VB versions." & vbLf &
            "# TEMPLATE|name|description  FIELD|name|label|type|x|y|width|required|default|validation|formula|indexed" & vbLf &
            "# SAMPLE|v1|v2... (stored fields in order)  REPORT|name|title|fields|group|sort|totals  END" & vbLf &
            "TEMPLATE|Home Appliances|Fridge, washer, furnace... serials, warranty, service - for insurance and repair." & vbLf &
            "FIELD|Appliance|Appliance|text|0|0|28|1||||1" & vbLf &
            "FIELD|Brand|Brand|text|1|0|20|0||||0" & vbLf &
            "FIELD|Model|Model|text|0|1|20|0||||0" & vbLf &
            "FIELD|Serial|Serial number|text|1|1|24|0||||1" & vbLf &
            "FIELD|Room|Room / location|text|0|2|20|0||||1" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|2|14|0||||0" & vbLf &
            "FIELD|Retailer|Bought from|text|0|3|24|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|1|3|14|0||||0" & vbLf &
            "FIELD|WarrantyUntil|Warranty until|date|0|4|14|0||||0" & vbLf &
            "FIELD|ReplaceValue|Replacement value|money|1|4|16|0||||0" & vbLf &
            "FIELD|Condition|Condition|text|0|5|16|0||list:Excellent;Good;Fair;Poor;Not working||0" & vbLf &
            "FIELD|LastService|Last service|date|1|5|14|0||||0" & vbLf &
            "FIELD|NextService|Next service due|date|0|6|16|0||||0" & vbLf &
            "FIELD|Notes|Notes (filter size, belt, manual location...)|memo|0|7|52|0||||0" & vbLf &
            "SAMPLE|Sample - Refrigerator (delete me)|Whirlpool|WRF535SWHZ|SAMPLE12345|Kitchen|2023-05-14|Sample Appliance Store|1299|2028-05-14|1499|Good|2025-11-02|2026-05-02|Water filter every 6 months. Manual in kitchen drawer." & vbLf &
            "SAMPLE|Sample - Furnace (delete me)|Carrier|58STA090|SAMPLE67890|Basement|2019-10-03|Sample Heating Co|4200|2029-10-03|5500|Good|2025-10-20|2026-10-20|Filter 16x25x1 monthly in winter." & vbLf &
            "REPORT|Insurance summary|Home Appliances - Insurance Summary|Appliance,Brand,Model,Serial,Room,ReplaceValue|Room|Appliance:asc|ReplaceValue" & vbLf &
            "REPORT|Service due list|Appliances - Service Due|Appliance,Room,LastService,NextService||NextService:asc|" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Electronics & Devices|TVs, computers, phones, tablets - serials, warranty, value." & vbLf &
            "FIELD|Device|Device|text|0|0|28|1||||1" & vbLf &
            "FIELD|Brand|Brand|text|1|0|20|0||||0" & vbLf &
            "FIELD|Model|Model|text|0|1|22|0||||0" & vbLf &
            "FIELD|Serial|Serial number|text|1|1|26|0||||1" & vbLf &
            "FIELD|Location|Location|text|0|2|20|0||||1" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|2|14|0||||0" & vbLf &
            "FIELD|Retailer|Bought from|text|0|3|24|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|1|3|14|0||||0" & vbLf &
            "FIELD|WarrantyUntil|Warranty until|date|0|4|14|0||||0" & vbLf &
            "FIELD|ReplaceValue|Replacement value|money|1|4|16|0||||0" & vbLf &
            "FIELD|Condition|Condition|text|0|5|16|0||list:Excellent;Good;Fair;Poor;Not working||0" & vbLf &
            "FIELD|Notes|Notes (passwords hint, accessories...)|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - Laptop (delete me)|Lenovo|ThinkPad X1|SAMPLE-PC-001|Office|2024-02-10|Sample Computers|1150|2027-02-10|1300|Excellent|Charger in desk drawer." & vbLf &
            "SAMPLE|Sample - TV (delete me)|Samsung|UN55TU7000|SAMPLE-TV-002|Living room|2022-11-25|Sample Electronics|479|2023-11-25|549|Good|Wall mount, remote + spare batteries in drawer." & vbLf &
            "REPORT|Insurance summary|Electronics - Insurance Summary|Device,Brand,Model,Serial,Location,ReplaceValue|Location|Device:asc|ReplaceValue" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Serial Numbers / Asset Register|One register of everything with a serial number or asset tag." & vbLf &
            "FIELD|Item|Item|text|0|0|30|1||||1" & vbLf &
            "FIELD|Category|Category|text|1|0|20|0||list:Appliance;Electronics;Tool;Vehicle;Furniture;Other||1" & vbLf &
            "FIELD|Brand|Brand|text|0|1|20|0||||0" & vbLf &
            "FIELD|Model|Model|text|1|1|22|0||||0" & vbLf &
            "FIELD|Serial|Serial number|text|0|2|26|0||||1" & vbLf &
            "FIELD|AssetTag|Asset tag|text|1|2|16|0||||0" & vbLf &
            "FIELD|Location|Location|text|0|3|20|0||||1" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|3|14|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|0|4|14|0||||0" & vbLf &
            "FIELD|ReplaceValue|Replacement value|money|1|4|16|0||||0" & vbLf &
            "FIELD|Insured|Insured?|yesno|0|5|10|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - Generator (delete me)|Tool|Generac|GP6500|SAMPLE-GEN-77|A-001|Garage|2021-08-19|899|999|1|Runs house essentials. Exercise monthly." & vbLf &
            "SAMPLE|Sample - Camera (delete me)|Electronics|Canon|EOS R50|SAMPLE-CAM-88|A-002|Office closet|2024-06-01|749|799|1|Two lenses, bag on top shelf." & vbLf &
            "REPORT|Asset register|Serial Numbers / Asset Register|Item,Category,Brand,Model,Serial,Location,ReplaceValue|Category|Item:asc|ReplaceValue" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Receipts & Purchases|Keep purchase records for warranty, returns and taxes." & vbLf &
            "FIELD|Item|Item purchased|text|0|0|32|1||||1" & vbLf &
            "FIELD|Store|Store / seller|text|1|0|26|0||||1" & vbLf &
            "FIELD|Date|Purchase date|date|0|1|14|0||||1" & vbLf &
            "FIELD|Amount|Amount paid|money|1|1|14|0||||0" & vbLf &
            "FIELD|Tax|Tax included|money|0|2|12|0||||0" & vbLf &
            "FIELD|Payment|Paid by|text|1|2|18|0||list:Cash;Card;Check;PayPal;Venmo;Other||0" & vbLf &
            "FIELD|Category|Category|text|0|3|20|0||list:Home;Electronics;Tools;Vehicle;Business;Medical;Other||1" & vbLf &
            "FIELD|WarrantyUntil|Warranty / return until|date|1|3|18|0||||0" & vbLf &
            "FIELD|ReceiptWhere|Receipt kept where|text|0|4|28|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|5|52|0||||0" & vbLf &
            "SAMPLE|Sample - Water heater (delete me)|Sample Home Store|2025-03-08|685.40|41.12|Card|Home|2031-03-08|Filing cabinet, Home folder|40 gal gas. Installed same day." & vbLf &
            "SAMPLE|Sample - Printer (delete me)|Sample Office Supply|2025-09-15|229.99|13.80|Card|Business|2026-09-15|Scanned, Receipts folder|Laser, duplex." & vbLf &
            "REPORT|Purchases by category|Receipts & Purchases by Category|Item,Store,Date,Amount,Tax|Category|Date:asc|Amount,Tax" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Vinyl Records (LPs)|Your LP collection: artist, condition, value." & vbLf &
            "FIELD|Title|Album title|text|0|0|36|1||||1" & vbLf &
            "FIELD|Artist|Artist|text|1|0|30|0||||1" & vbLf &
            "FIELD|Year|Year|number|0|1|10|0||range:1900:2100||0" & vbLf &
            "FIELD|Label|Label|text|1|1|22|0||||0" & vbLf &
            "FIELD|Catalog|Catalog no.|text|0|2|18|0||||0" & vbLf &
            "FIELD|Genre|Genre|text|1|2|18|0||list:Rock;Jazz;Blues;Country;Classical;Pop;Soul;Other||1" & vbLf &
            "FIELD|Condition|Vinyl condition|text|0|3|16|0||list:Mint;Near Mint;Very Good+;Very Good;Good;Fair;Poor||0" & vbLf &
            "FIELD|CoverCond|Cover condition|text|1|3|16|0||list:Mint;Near Mint;Very Good+;Very Good;Good;Fair;Poor||0" & vbLf &
            "FIELD|Purchased|Bought|date|0|4|14|0||||0" & vbLf &
            "FIELD|Price|Paid|money|1|4|12|0||||0" & vbLf &
            "FIELD|Value|Est. value|money|0|5|12|0||||0" & vbLf &
            "FIELD|Location|Shelf / box|text|1|5|18|0||||0" & vbLf &
            "FIELD|Notes|Notes (pressing, inserts...)|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - Kind of Blue (delete me)|Miles Davis|1959|Columbia|CS 8163|Jazz|Very Good+|Very Good|2018-04-21|35|60|Shelf A|Stereo reissue, sounds great." & vbLf &
            "SAMPLE|Sample - Abbey Road (delete me)|The Beatles|1969|Apple|SO-383|Rock|Near Mint|Very Good+|2020-09-12|48|85|Shelf A|US pressing." & vbLf &
            "REPORT|Collection by genre|Vinyl Records by Genre|Artist,Title,Year,Condition,Value|Genre|Artist:asc|Value" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Maintenance Schedule|Home, vehicle and equipment upkeep: what's due and when." & vbLf &
            "FIELD|Task|Maintenance task|text|0|0|34|1||||1" & vbLf &
            "FIELD|ForWhat|For (house, car, mower...)|text|1|0|26|0||||1" & vbLf &
            "FIELD|EveryMonths|Every (months)|number|0|1|14|0||range:1:120||0" & vbLf &
            "FIELD|LastDone|Last done|date|1|1|14|0||||0" & vbLf &
            "FIELD|NextDue|Next due|date|0|2|14|0||||1" & vbLf &
            "FIELD|DoneBy|Done by|text|1|2|24|0||||0" & vbLf &
            "FIELD|Cost|Last cost|money|0|3|12|0||||0" & vbLf &
            "FIELD|Priority|Priority|text|1|3|14|0||list:High;Normal;Low||0" & vbLf &
            "FIELD|Notes|Notes (parts, sizes, how-to)|memo|0|4|52|0||||0" & vbLf &
            "SAMPLE|Sample - Change furnace filter (delete me)|House furnace|1|2025-12-01|2026-01-01|Me|8|Normal|16x25x1, arrow toward furnace." & vbLf &
            "SAMPLE|Sample - Oil change (delete me)|Sample pickup truck|6|2025-10-15|2026-04-15|Sample Auto Shop|59.95|High|5W-30, 6 quarts." & vbLf &
            "REPORT|Due list|Maintenance Due List|Task,ForWhat,NextDue,Priority,Cost||NextDue:asc|Cost" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Contacts / Address Book|People, phones, emails, addresses." & vbLf &
            "FIELD|Name|Name|text|0|0|30|1||||1" & vbLf &
            "FIELD|Company|Company|text|1|0|28|0||||0" & vbLf &
            "FIELD|Phone|Phone|text|0|1|20|0||||0" & vbLf &
            "FIELD|Mobile|Mobile|text|1|1|20|0||||0" & vbLf &
            "FIELD|Email|Email|text|0|2|32|0||||0" & vbLf &
            "FIELD|Address|Address|text|1|2|40|0||||0" & vbLf &
            "FIELD|City|City|text|0|3|22|0||||1" & vbLf &
            "FIELD|Birthday|Birthday|date|1|3|14|0||||0" & vbLf &
            "FIELD|Customer|Customer?|yesno|0|4|11|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|5|52|0||||0" & vbLf &
            "SAMPLE|Sample - Jane Doe (delete me)|Sample Plumbing|217-555-0101|217-555-0102|jane@example.com|123 Sample St|Charleston|1980-05-04|1|Prefers texting." & vbLf &
            "SAMPLE|Sample - John Smith (delete me)||217-555-0111||john@example.com|456 Example Ave|Mattoon||0|Neighbor, has spare key." & vbLf &
            "REPORT|Address book|Address Book|Name,Phone,Mobile,Email,City||Name:asc|" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Inventory / Stock|Stock on hand with automatic value (Qty x Price)." & vbLf &
            "FIELD|Item|Item|text|0|0|32|1||||1" & vbLf &
            "FIELD|SKU|SKU / part no.|text|1|0|20|0||||1" & vbLf &
            "FIELD|Category|Category|text|0|1|20|0||||1" & vbLf &
            "FIELD|Qty|Qty on hand|number|1|1|12|0||range:0:||0" & vbLf &
            "FIELD|Cost|Unit cost|money|0|2|12|0||||0" & vbLf &
            "FIELD|Price|Unit price|money|1|2|12|0||||0" & vbLf &
            "FIELD|Value|Stock value|money|0|3|14|0|||Qty*Price|0" & vbLf &
            "FIELD|Reorder|Reorder at|number|1|3|12|0||||0" & vbLf &
            "FIELD|Location|Bin / shelf|text|0|4|18|0||||0" & vbLf &
            "FIELD|Supplier|Supplier|text|1|4|26|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|5|52|0||||0" & vbLf &
            "SAMPLE|Sample - HDMI cable 6ft (delete me)|HDMI-6|Cables|14|3.20|9.99|5|Bin B2|Sample Supply Co|" & vbLf &
            "SAMPLE|Sample - SSD 500GB (delete me)|SSD-500|Drives|3|38.50|64.99|2|Shelf 1|Sample Supply Co|Below reorder soon." & vbLf &
            "REPORT|Stock value|Inventory Value by Category|Item,SKU,Qty,Price,Value|Category|Item:asc|Value" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Books|Home library: author, shelf, lent to whom." & vbLf &
            "FIELD|Title|Title|text|0|0|38|1||||1" & vbLf &
            "FIELD|Author|Author|text|1|0|28|0||||1" & vbLf &
            "FIELD|Year|Year|number|0|1|10|0||range:1000:2100||0" & vbLf &
            "FIELD|ISBN|ISBN|text|1|1|20|0||||0" & vbLf &
            "FIELD|Genre|Genre|text|0|2|18|0||list:Fiction;Mystery;Sci-Fi;History;Reference;Religion;Other||1" & vbLf &
            "FIELD|Format|Format|text|1|2|16|0||list:Hardcover;Paperback;eBook;Audiobook||0" & vbLf &
            "FIELD|Shelf|Shelf|text|0|3|16|0||||0" & vbLf &
            "FIELD|LentTo|Lent to|text|1|3|24|0||||0" & vbLf &
            "FIELD|Value|Est. value|money|0|4|12|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|5|52|0||||0" & vbLf &
            "SAMPLE|Sample - The Hobbit (delete me)|J.R.R. Tolkien|1937||Fiction|Paperback|Shelf 2||18|" & vbLf &
            "SAMPLE|Sample - Chilton Manual (delete me)|Chilton|2015||Reference|Paperback|Garage shelf||25|Truck repair manual." & vbLf &
            "REPORT|Library list|Book Library|Author,Title,Year,Shelf,Value|Genre|Author:asc|Value" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Movies|DVD/Blu-ray/streaming collection." & vbLf &
            "FIELD|Title|Title|text|0|0|38|1||||1" & vbLf &
            "FIELD|Year|Year|number|1|0|10|0||range:1900:2100||0" & vbLf &
            "FIELD|Genre|Genre|text|0|1|18|0||list:Action;Comedy;Drama;Western;Sci-Fi;Horror;Family;Other||1" & vbLf &
            "FIELD|Format|Format|text|1|1|16|0||list:DVD;Blu-ray;4K;VHS;Digital||0" & vbLf &
            "FIELD|Rating|Rating|text|0|2|10|0||list:G;PG;PG-13;R;Not Rated||0" & vbLf &
            "FIELD|Location|Shelf / box|text|1|2|18|0||||0" & vbLf &
            "FIELD|Value|Est. value|money|0|3|12|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|4|52|0||||0" & vbLf &
            "SAMPLE|Sample - Casablanca (delete me)|1942|Drama|Blu-ray|PG|Shelf 1|15|" & vbLf &
            "SAMPLE|Sample - Toy Story (delete me)|1995|Family|DVD|G|Kids shelf|8|" & vbLf &
            "REPORT|Movie list|Movie Collection|Title,Year,Format,Location,Value|Genre|Title:asc|Value" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Tools & Equipment|Shop tools: serials, value, where they live." & vbLf &
            "FIELD|Tool|Tool|text|0|0|32|1||||1" & vbLf &
            "FIELD|Brand|Brand|text|1|0|20|0||||0" & vbLf &
            "FIELD|Model|Model|text|0|1|22|0||||0" & vbLf &
            "FIELD|Serial|Serial number|text|1|1|24|0||||1" & vbLf &
            "FIELD|Location|Location|text|0|2|20|0||||1" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|2|14|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|0|3|14|0||||0" & vbLf &
            "FIELD|ReplaceValue|Replacement value|money|1|3|16|0||||0" & vbLf &
            "FIELD|Condition|Condition|text|0|4|16|0||list:Excellent;Good;Fair;Poor;Not working||0" & vbLf &
            "FIELD|LentTo|Lent to|text|1|4|24|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|5|52|0||||0" & vbLf &
            "SAMPLE|Sample - Cordless drill (delete me)|DeWalt|DCD771|SAMPLE-DRILL-1|Garage bench|2023-06-17|99|129|Good||Two batteries + charger." & vbLf &
            "SAMPLE|Sample - Air compressor (delete me)|Craftsman|6 gal pancake|SAMPLE-COMP-2|Garage corner|2020-01-11|149|179|Fair||Drain tank after use." & vbLf &
            "REPORT|Insurance summary|Tools - Insurance Summary|Tool,Brand,Model,Serial,Location,ReplaceValue|Location|Tool:asc|ReplaceValue" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Vehicles|Cars/trucks: VIN, service, insurance, value." & vbLf &
            "FIELD|Vehicle|Vehicle (year make model)|text|0|0|34|1||||1" & vbLf &
            "FIELD|VIN|VIN|text|1|0|26|0||||1" & vbLf &
            "FIELD|Plate|License plate|text|0|1|16|0||||0" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|1|14|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|0|2|14|0||||0" & vbLf &
            "FIELD|Value|Current value|money|1|2|14|0||||0" & vbLf &
            "FIELD|Insurer|Insurance company|text|0|3|26|0||||0" & vbLf &
            "FIELD|Policy|Policy no.|text|1|3|20|0||||0" & vbLf &
            "FIELD|Miles|Miles|number|0|4|14|0||||0" & vbLf &
            "FIELD|LastService|Last service|date|1|4|14|0||||0" & vbLf &
            "FIELD|NextService|Next service due|date|0|5|16|0||||0" & vbLf &
            "FIELD|Notes|Notes (tire size, oil...)|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - 2018 Pickup (delete me)|SAMPLEVIN12345678|SAMPLE1|2021-04-02|18500|14200|Sample Insurance|POL-SAMPLE-1|86400|2025-10-15|2026-04-15|Tires 265/70R17. Oil 5W-30." & vbLf &
            "SAMPLE|Sample - 2015 Sedan (delete me)|SAMPLEVIN87654321|SAMPLE2|2019-08-20|9800|6100|Sample Insurance|POL-SAMPLE-2|121300|2025-09-01|2026-03-01|" & vbLf &
            "REPORT|Vehicle summary|Vehicles - Insurance Summary|Vehicle,VIN,Plate,Insurer,Policy,Value||Vehicle:asc|Value" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Home Inventory for Insurance|Room-by-room contents for an insurance claim." & vbLf &
            "FIELD|Item|Item|text|0|0|32|1||||1" & vbLf &
            "FIELD|Room|Room|text|1|0|20|0||||1" & vbLf &
            "FIELD|Brand|Brand|text|0|1|20|0||||0" & vbLf &
            "FIELD|Model|Model|text|1|1|22|0||||0" & vbLf &
            "FIELD|Serial|Serial number|text|0|2|24|0||||0" & vbLf &
            "FIELD|Purchased|Purchase date|date|1|2|14|0||||0" & vbLf &
            "FIELD|Price|Purchase price|money|0|3|14|0||||0" & vbLf &
            "FIELD|ReplaceValue|Replacement value|money|1|3|16|0||||0" & vbLf &
            "FIELD|Qty|Qty|number|0|4|10|0||range:1:||0" & vbLf &
            "FIELD|TotalValue|Total value|money|1|4|14|0|||Qty*ReplaceValue|0" & vbLf &
            "FIELD|PhotoNote|Photo / receipt note|text|0|5|36|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - Sofa (delete me)|Living room|Sample Furniture|3-seat||2022-03-12|899|1099|1|Photo: living-room-01.jpg|" & vbLf &
            "SAMPLE|Sample - Dining chairs (delete me)|Dining room|Sample Furniture|Oak||2020-07-04|120|150|6|Receipt in Home folder|" & vbLf &
            "REPORT|Insurance inventory|Home Inventory for Insurance|Item,Room,Brand,Serial,Qty,ReplaceValue,TotalValue|Room|Item:asc|TotalValue" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Service / Repair Log|Repairs done: what, when, cost, warranty on the repair." & vbLf &
            "FIELD|Item|Item repaired|text|0|0|32|1||||1" & vbLf &
            "FIELD|Date|Date|date|1|0|14|0||||1" & vbLf &
            "FIELD|Problem|Problem|text|0|1|40|0||||0" & vbLf &
            "FIELD|WorkDone|Work done|memo|0|2|52|0||||0" & vbLf &
            "FIELD|Shop|Shop / who did it|text|0|4|28|0||||0" & vbLf &
            "FIELD|Cost|Cost|money|1|4|12|0||||0" & vbLf &
            "FIELD|Parts|Parts used|text|0|5|36|0||||0" & vbLf &
            "FIELD|WarrantyUntil|Repair warranty until|date|1|5|18|0||||0" & vbLf &
            "FIELD|Notes|Notes|memo|0|6|52|0||||0" & vbLf &
            "SAMPLE|Sample - Washer pump (delete me)|2025-08-14|Would not drain|Replaced drain pump, tested full cycle.|Sample Appliance Repair|215.00|Pump WPW10536347|2026-08-14|" & vbLf &
            "SAMPLE|Sample - Truck brakes (delete me)|2025-10-15|Grinding front brakes|Pads + rotors, front.|Sample Auto Shop|389.50|Pads, 2 rotors|2027-10-15|" & vbLf &
            "REPORT|Repair history|Service / Repair History|Date,Item,Problem,Shop,Cost||Date:asc|Cost" & vbLf &
            "END" & vbLf &
            "TEMPLATE|Memberships & Subscriptions|Renewals, costs, auto-renew traps." & vbLf &
            "FIELD|Name|Membership / subscription|text|0|0|34|1||||1" & vbLf &
            "FIELD|Provider|Provider|text|1|0|28|0||||0" & vbLf &
            "FIELD|Cost|Cost|money|0|1|12|0||||0" & vbLf &
            "FIELD|Period|Period|text|1|1|14|0||list:Monthly;Yearly;Weekly;One-time||0" & vbLf &
            "FIELD|YearlyCost|Yearly cost|money|0|2|14|0|||IF(Period=""Monthly"",Cost*12,IF(Period=""Weekly"",Cost*52,Cost))|0" & vbLf &
            "FIELD|Renews|Renews / expires|date|1|2|16|0||||1" & vbLf &
            "FIELD|AutoRenew|Auto-renew?|yesno|0|3|12|0||||0" & vbLf &
            "FIELD|Account|Account / member no.|text|1|3|26|0||||0" & vbLf &
            "FIELD|Notes|Notes (cancel how...)|memo|0|4|52|0||||0" & vbLf &
            "SAMPLE|Sample - Streaming service (delete me)|Sample Video|15.99|Monthly|2026-01-15|1|acct-sample-1|Cancel on website, Account page." & vbLf &
            "SAMPLE|Sample - Auto club (delete me)|Sample Auto Club|89|Yearly|2026-06-01|0|MEM-SAMPLE-2|Renew by mail." & vbLf &
            "REPORT|Renewal list|Memberships & Subscriptions|Name,Provider,Cost,Period,YearlyCost,Renews||Renews:asc|YearlyCost" & vbLf &
            "END" & vbLf

    End Module

End Namespace
