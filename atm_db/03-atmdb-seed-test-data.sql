USE AtmDb;
GO

-- INSERT DATA: Account
INSERT INTO Account ([Name], Balance)
SELECT V.[Name], V.Balance
FROM (VALUES
    ('Checking', 2450.00),
    ('Savings', 8200.00)
) AS V([Name], Balance)
WHERE NOT EXISTS (
    SELECT 1
    FROM Account A
    WHERE A.[Name] = V.[Name]
);
GO

-- INSERT DATA: Transaction
INSERT INTO [Transaction] ([Description], Amount, AccountId, TransactionTypeId, CreatedAt)
SELECT V.[Description], V.Amount, V.AccountId, V.TransactionTypeId, GETDATE()
FROM (VALUES
    ('Cash withdrawal', 80.00, 1, 2),
    ('Cash deposit', 1000.00, 2, 1),
    ('Transfer to Savings', 300.00, 1, 3),
    ('Transfer from Checking', 300.00, 2, 3),
    ('Cash withdrawal', 120.00, 1, 2),
    ('Cash deposit', 500.00, 1, 1)
) AS V([Description], Amount, AccountId, TransactionTypeId)
WHERE NOT EXISTS (
    SELECT 1
    FROM [Transaction] T
    WHERE T.AccountId = V.AccountId
      AND T.[Description] = V.[Description]
      AND T.Amount = V.Amount
);
GO