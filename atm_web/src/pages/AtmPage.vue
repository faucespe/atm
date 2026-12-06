<template>
    <main class="atm">
        <AppHeader />

        <v-alert v-if="accountsError" type="error" variant="tonal">
            Could not load the accounts. Check that the API is running.
            <template #append>
                <v-btn variant="text" @click="loadAccounts()">Retry</v-btn>
            </template>
        </v-alert>

        <section class="atm__accounts">
            <AccountCard
                v-for="account in accounts"
                :key="account.id"
                :account="account"
                :selected="account.id === selectedAccountId"
                @select="selectedAccountId = $event"
            />
            <template v-if="loadingAccounts && accounts.length === 0">
                <v-skeleton-loader v-for="n in 2" :key="n" type="article" />
            </template>
        </section>

        <div v-if="accounts.length > 0" class="atm__content">
            <TransactionForm v-model="selectedAccountId" :accounts="accounts" @completed="refresh" />
            <TransactionHistory :transactions="transactions" :loading="loadingTransactions" />
        </div>
    </main>
</template>

<script setup lang="ts">
import AccountCard from '@components/AccountCard.vue';
import AppHeader from '@components/AppHeader.vue';
import TransactionForm from '@components/TransactionForm.vue';
import TransactionHistory from '@components/TransactionHistory.vue';
import { useAccountsRequest, useAccountTransactionsRequest } from '@services/account.service';
import { computed, onMounted, ref, watch } from 'vue';

const selectedAccountId = ref<number | null>(null);

const {
    data: accountsResponse,
    error: accountsError,
    isFetching: loadingAccounts,
    execute: loadAccounts,
} = useAccountsRequest();

const {
    data: transactionsResponse,
    isFetching: loadingTransactions,
    execute: loadTransactions,
} = useAccountTransactionsRequest(selectedAccountId);

const accounts = computed(() => accountsResponse.value?.data ?? []);
const transactions = computed(() => transactionsResponse.value?.data ?? []);

// Select the first account when the list loads
watch(accounts, (list) => {
    if (!list.some((a) => a.id === selectedAccountId.value)) {
        selectedAccountId.value = list[0]?.id ?? null;
    }
});

watch(selectedAccountId, (id) => {
    transactionsResponse.value = null;

    if (id !== null) {
        loadTransactions();
    }
});

function refresh() {
    loadAccounts();
    loadTransactions();
}

onMounted(() => loadAccounts());
</script>

<style scoped lang="scss">
.atm {
    display: flex;
    flex-direction: column;
    gap: 1.6rem;
    max-width: 112rem;
    padding: 1.6rem;
    margin: 0 auto;

    &__accounts {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 1.2rem;
    }

    &__content {
        display: grid;
        gap: 1.6rem;
        align-items: start;
    }

    @media (min-width: 600px) {
        &__accounts {
            gap: 1.6rem;
        }
    }

    @media (min-width: 960px) {
        padding: 2.4rem;

        &__content {
            grid-template-columns: 38rem 1fr;
        }
    }
}
</style>
