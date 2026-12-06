import type { Account, Transaction } from '@models';
import type { ApiResponse } from '@types';
import { computed, type Ref } from 'vue';
import { useApi } from './api';

export function useAccountsRequest() {
    return useApi('/api/accounts').get().json<ApiResponse<Account[]>>();
}

export function useAccountTransactionsRequest(accountId: Ref<number | null>) {
    const url = computed(() => `/api/accounts/${accountId.value}/transactions`);

    return useApi(url).get().json<ApiResponse<Transaction[]>>();
}
