import type { ApiResponse, CreateTransactionRequest, CreateTransferRequest, TransferResult } from '@types';
import { useApi } from './api';

export function useDepositRequest(payload: () => CreateTransactionRequest) {
    return useApi('/api/transactions/deposit').post(payload).json<ApiResponse<CreateTransactionRequest>>();
}

export function useWithdrawRequest(payload: () => CreateTransactionRequest) {
    return useApi('/api/transactions/withdraw').post(payload).json<ApiResponse<CreateTransactionRequest>>();
}

export function useTransferRequest(payload: () => CreateTransferRequest) {
    return useApi('/api/transactions/transfer').post(payload).json<ApiResponse<TransferResult>>();
}
