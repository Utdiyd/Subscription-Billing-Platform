import json
from urllib.request import Request, urlopen
from urllib.error import HTTPError

BASE_URL = 'http://localhost:5161/api'


def request(method, path, token=None, body=None):
    url = BASE_URL + path
    data = None
    headers = {'Content-Type': 'application/json'}
    if token:
        headers['Authorization'] = f'Bearer {token}'
    if body is not None:
        data = json.dumps(body).encode('utf-8')
    req = Request(url, data=data, headers=headers, method=method)
    try:
        with urlopen(req, timeout=30) as resp:
            return json.loads(resp.read().decode('utf-8'))
    except HTTPError as err:
        try:
            text = err.read().decode('utf-8')
            return {'error': text, 'status': err.code}
        except Exception:
            return {'error': str(err), 'status': err.code}
    except Exception as ex:
        return {'error': str(ex)}


def print_section(title):
    print('\n' + '=' * 10 + ' ' + title + ' ' + '=' * 10)


def main():
    print_section('LOGIN')
    emp1 = request('POST', '/auth/login', body={'Email': 'velan@techcorp.com', 'Password': 'Admin@123'})
    emp2 = request('POST', '/auth/login', body={'Email': 'priya@retailpro.com', 'Password': 'Admin@123'})
    print('employee1:', emp1)
    print('employee2:', emp2)

    print_section('REGISTER MANAGER')
    mgr_reg = request('POST', '/auth/register', body={
        'Name': 'Manager One',
        'Email': 'manager1@techcorp.com',
        'Contact': '9000000004',
        'Password': 'Admin@123',
        'Role': 0,
        'tenantId': emp1.get('tenantId')
    })
    print('mgr_reg:', mgr_reg)
    mgr = request('POST', '/auth/login', body={'Email': 'manager1@techcorp.com', 'Password': 'Admin@123'})
    print('manager login:', mgr)

    emp1_token = emp1.get('token')
    emp2_token = emp2.get('token')
    mgr_token = mgr.get('token')

    print_section('TENANT SCOPE')
    plans1 = request('GET', '/plan/active', token=emp1_token)
    plans2 = request('GET', '/plan/active', token=emp2_token)
    print('tenant1 plans count:', len(plans1) if isinstance(plans1, list) else plans1)
    print('tenant2 plans count:', len(plans2) if isinstance(plans2, list) else plans2)

    print_section('PLAN CREATE')
    plan_emp = request('POST', '/plan', token=emp1_token, body={
        'Name': 'Temp Plan', 'Price': 123, 'Currency': 'INR', 'Plan_Duration': 1,
        'IsTrial': False, 'TrialDays': 0, 'Description': 'Temp plan'
    })
    print('employee plan create:', plan_emp)
    plan_mgr = request('POST', '/plan', token=mgr_token, body={
        'Name': 'Manager Plan', 'Price': 321, 'Currency': 'INR', 'Plan_Duration': 1,
        'IsTrial': False, 'TrialDays': 0, 'Description': 'Manager created plan'
    })
    print('manager plan create:', plan_mgr)

    print_section('CUSTOMER CREATE')
    cust = request('POST', '/customer', token=emp1_token, body={
        'Name': 'Test Customer', 'Email': 'testcustomer@techcorp.com',
        'Contact': '9000001000', 'Company': 'TechCorp Solutions'
    })
    print('customer create:', cust)

    print_section('SUBSCRIPTIONS')
    subs = request('GET', '/subscription', token=emp1_token)
    print('subscriptions:', subs if isinstance(subs, list) else subs)
    sub_id = None
    if isinstance(subs, list) and subs:
        first_sub = subs[0]
        sub_id = first_sub.get('subscription_Id') or first_sub.get('Subscription_Id') or first_sub.get('subscriptionId')
    plan2_id = None
    if isinstance(plans1, list) and len(plans1) > 1:
        second_plan = plans1[1]
        plan2_id = second_plan.get('plan_Id') or second_plan.get('Plan_Id') or second_plan.get('planId')
    print('sub_id:', sub_id)
    print('plan2_id:', plan2_id)

    print_section('CHANGE PLAN')
    change = None
    if sub_id and plan2_id:
        change = request('PATCH', f'/subscription/{sub_id}/change-plan/{plan2_id}', token=emp1_token, body={})
    print('change plan:', change)

    print_section('CROSS-TENANT ACCESS')
    cross_plan = request('GET', f'/plan/{plan2_id}', token=emp2_token) if plan2_id else None
    cross_sub = request('GET', f'/subscription/{sub_id}', token=emp2_token) if sub_id else None
    cross_inv = request('GET', f'/invoice/subscription/{sub_id}', token=emp2_token) if sub_id else None
    print('other tenant plan access:', cross_plan)
    print('other tenant sub access:', cross_sub)
    print('other tenant invoice access:', cross_inv)

    print_section('INVOICE LIST')
    invoices = request('GET', f'/invoice/subscription/{sub_id}', token=emp1_token) if sub_id else None
    print('invoices:', invoices)

    if isinstance(invoices, list) and invoices:
        invoice_id = invoices[0].get('invoice_Id') or invoices[0].get('InvoiceId') or invoices[0].get('invoiceId')
        print_section('PAYMENT')
        pay = request('POST', '/invoice/payment', token=emp1_token, body={
            'InvoiceId': invoice_id,
            'Amount': invoices[0].get('totalAmount') or invoices[0].get('TotalAmount'),
            'PaymentMethod': 'UPI'
        })
        print('payment result:', pay)

if __name__ == '__main__':
    main()
