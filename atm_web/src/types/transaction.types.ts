import type { Transaction } from '@models';

export type TransactionMode = 'deposit' | 'withdraw' | 'transfer';

export type CreateTransactionRequest = {
    description: string;
    accountId: number;
    amount: number;
}

export type CreateTransferRequest = {
    description: string;
    fromAccountId: number;
    toAccountId: number;
    amount: number;
}

export type TransferResult = {
    outgoing: Transaction;
    incoming: Transaction;
}
