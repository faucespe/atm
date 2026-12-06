USE AtmDb;
GO

INSERT INTO TransactionType (Id, [Type])
SELECT V.Id, V.[Type]
FROM (VALUES
    (1, 'Deposit'),
    (2, 'Withdrawal'),
    (3, 'Transfer')
) AS V(Id, [Type])
WHERE NOT EXISTS (
    SELECT 1
    FROM TransactionType TT
    WHERE TT.Id = V.Id
);
GO
