import type { TransactionType } from './transaction-type.model';

export type Transaction = {
    id: number;
    description: string;
    amount: number;
    accountId: number;
    transactionTypeId: number;
    createdAt: string | null;
    transactionType: TransactionType;
}
