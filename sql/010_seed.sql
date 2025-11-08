/* -----------------------------------------
   4) Seed demo data (safe to re-run)
   ----------------------------------------- */

-- Partner A: valid OIB (example test OIB), no policies yet
IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE ExternalCode = 'EXTERNAL0001')
BEGIN
    INSERT INTO dbo.Partners
        (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId,
         CreateByUser, IsForeign, ExternalCode, Gender)
    VALUES
        (N'Ana', N'Horvat', N'Ilica 1', '12345678901234567890', '51954801060', 1,
         N'demo@example.com', 0, N'EXTERNAL0001', 'F');
END;

-- Partner B: no OIB provided (allowed), will have high-value policy
IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE ExternalCode = 'EXTERNAL0002')
BEGIN
    INSERT INTO dbo.Partners
        (FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId,
         CreateByUser, IsForeign, ExternalCode, Gender)
    VALUES
        (N'Ivan', N'Kovač', N'Slavonska 2', '00000000000000000001', NULL, 2,
         N'ops@example.com', 0, N'EXTERNAL0002', 'M');
END;

-- Seed a couple of policies for Partner B to trigger the star rule
DECLARE @PartnerB INT = (SELECT TOP 1 PartnerId FROM dbo.Partners WHERE ExternalCode = 'EXTERNAL0002');

IF NOT EXISTS (SELECT 1 FROM dbo.Policies WHERE PartnerId = @PartnerB)
BEGIN
    INSERT INTO dbo.Policies (PartnerId, PolicyNumber, Amount)
    VALUES
        (@PartnerB, N'POLICY00001', 1200.00),
        (@PartnerB, N'POLICY00002', 5600.00); -- >= 5000 → should mark with *
END;
GO