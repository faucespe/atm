<template>
    <form class="transaction-form" @submit.prevent="submit">
        <v-tabs v-model="mode" color="primary" :ripple="false" grow>
            <v-tab value="deposit" prepend-icon="mdi-download">Deposit</v-tab>
            <v-tab value="withdraw" prepend-icon="mdi-upload">Withdraw</v-tab>
            <v-tab value="transfer" prepend-icon="mdi-swap-horizontal">Transfer</v-tab>
        </v-tabs>

        <v-select
            v-model="accountId"
            :items="accounts"
            item-title="name"
            item-value="id"
            :label="mode === 'transfer' ? 'From account' : 'Account'"
            variant="outlined"
            hide-details
        />

        <v-select
            v-if="mode === 'transfer'"
            v-model="toAccountId"
            :items="otherAccounts"
            item-title="name"
            item-value="id"
            label="To account"
            variant="outlined"
            hide-details
        />

        <v-text-field
            v-model="amountText"
            label="Amount"
            prefix="$"
            inputmode="decimal"
            variant="outlined"
            hide-details="auto"
            :error-messages="amountError"
        />

        <v-alert v-if="feedback" :type="feedback.type" variant="tonal">
            {{ feedback.messages.join(' ') }}
        </v-alert>

        <v-btn type="submit" color="primary" size="x-large" block :disabled="!canSubmit" :loading="isLoading">
            {{ confirmLabel }}
        </v-btn>
    </form>
</template>

<script setup lang="ts">
import type { Account } from '@models';
import { useDepositRequest, useTransferRequest, useWithdrawRequest } from '@services/transaction.service';
import type { ApiResponse, TransactionMode } from '@types';
import { computed, ref, watch } from 'vue';

const props = defineProps<{
    accounts: Account[];
}>();

const emit = defineEmits<{
    completed: [];
}>();

const accountId = defineModel<number | null>({ required: true });

const mode = ref<TransactionMode>('deposit');
const toAccountId = ref<number | null>(null);
const amountText = ref('');
const feedback = ref<{ type: 'success' | 'error'; messages: string[] } | null>(null);

const fromAccount = computed(() => props.accounts.find((a) => a.id === accountId.value));
const otherAccounts = computed(() => props.accounts.filter((a) => a.id !== accountId.value));
const amount = computed(() => Number(amountText.value));

const amountError = computed(() => {
    if (!amountText.value) {
        return '';
    }

    if (isNaN(amount.value) || amount.value <= 0) {
        return 'Enter a valid amount';
    }

    if (mode.value !== 'deposit' && fromAccount.value && amount.value > fromAccount.value.balance) {
        return 'Insufficient funds';
    }

    return '';
});

// The API requires a description, so it is built from the selected operation
const description = computed(() => {
    if (mode.value === 'deposit') {
        return 'Cash deposit';
    }

    if (mode.value === 'withdraw') {
        return 'Cash withdrawal';
    }

    const to = props.accounts.find((a) => a.id === toAccountId.value);

    return `Transfer from ${fromAccount.value?.name} to ${to?.name}`;
});

const deposit = useDepositRequest(() => ({
    description: description.value,
    accountId: accountId.value!,
    amount: amount.value,
}));

const withdraw = useWithdrawRequest(() => ({
    description: description.value,
    accountId: accountId.value!,
    amount: amount.value,
}));

const transfer = useTransferRequest(() => ({
    description: description.value,
    fromAccountId: accountId.value!,
    toAccountId: toAccountId.value!,
    amount: amount.value,
}));

const requests = { deposit, withdraw, transfer };

const isLoading = computed(() => deposit.isFetching.value || withdraw.isFetching.value || transfer.isFetching.value);

const canSubmit = computed(() => {
    const hasDestination = mode.value !== 'transfer' || toAccountId.value !== null;

    return !!amountText.value && !amountError.value && hasDestination && !isLoading.value;
});

const confirmLabel = computed(() => {
    if (mode.value === 'deposit') {
        return 'Confirm deposit';
    }

    return mode.value === 'withdraw' ? 'Confirm withdrawal' : 'Confirm transfer';
});

// The destination account must be different from the source account
watch([mode, accountId], () => {
    toAccountId.value = otherAccounts.value[0]?.id ?? null;
});

watch(mode, () => {
    amountText.value = '';
    feedback.value = null;
});

async function submit() {
    const request = requests[mode.value];

    feedback.value = null;
    await request.execute();

    const response = request.data.value as ApiResponse<unknown> | null;
    const messages = response?.messages?.length ? response.messages : ['Could not complete the transaction.'];

    if (response?.success) {
        feedback.value = { type: 'success', messages };
        amountText.value = '';
        emit('completed');
    } else {
        feedback.value = { type: 'error', messages };
    }
}
</script>

<style scoped lang="scss">
.transaction-form {
    display: flex;
    flex-direction: column;
    gap: 1.6rem;
    padding: 1.6rem;
    background: white;
    border: 0.1rem solid var(--atm-color-border);
    border-radius: var(--atm-radius);
}
</style>
