// TComPtr<T> is a COM smart pointer: it owns one reference to a COM object.
//
// Requirements for T:
//   - T must provide AddRef() and Release() (as IUnknown does).
//     TComPtr calls AddRef() when copied and Release() when destroyed or reset.
//   - QueryInterface() is only needed if As() or CopyTo(riid, ...) is used.
//   - Plain C++ classes without these methods cannot be used as T.
//
// Usage:
//   - Use GetAddressOf() / ReleaseAndGetAddressOf() to receive an object from a
//     creation function (the returned object already holds one reference).
//   - Use Get() to pass the raw pointer to APIs. Do not wrap it in another TComPtr.
//   - Do not call Release() yourself; the destructor or Reset() does it.
#pragma once

#include <wrl/client.h>

namespace Details = ::Microsoft::WRL::Details;
using ::Microsoft::WRL::WeakRef;
using ::Microsoft::WRL::AgileRef;

/*
* This implementation is 1:1 copy of ComPtr from Microsoft::WRL::ComPtr, as of 27/12/2026
*/
template <typename T>
class TComPtr
{
public:
    typedef T InterfaceType;

protected:
    InterfaceType* ptr_;
    template<class U> friend class TComPtr;

    void InternalAddRef() const throw()
    {
        if (ptr_ != nullptr)
        {
            ptr_->AddRef();
        }
    }

    unsigned long InternalRelease() throw()
    {
        unsigned long ref = 0;
        T* temp = ptr_;

        if (temp != nullptr)
        {
            ptr_ = nullptr;
            ref = temp->Release();
        }

        return ref;
    }

public:
#pragma region constructors
    TComPtr() throw() : ptr_(nullptr)
    {
    }

    TComPtr(decltype(__nullptr)) throw() : ptr_(nullptr)
    {
    }

    template<class U>
    TComPtr(_In_opt_ U* other) throw() : ptr_(other)
    {
        InternalAddRef();
    }

    TComPtr(const TComPtr& other) throw() : ptr_(other.ptr_)
    {
        InternalAddRef();
    }

    // copy constructor that allows to instantiate class when U* is convertible to T*
    template<class U>
    TComPtr(const TComPtr<U>& other, typename Details::EnableIf<Details::IsConvertible<U*, T*>::value, void*>::type* = 0) throw() :
        ptr_(other.ptr_)
    {
        InternalAddRef();
    }

    TComPtr(_Inout_ TComPtr&& other) throw() : ptr_(nullptr)
    {
        if (this != reinterpret_cast<TComPtr*>(&reinterpret_cast<unsigned char&>(other)))
        {
            Swap(other);
        }
    }

    // Move constructor that allows instantiation of a class when U* is convertible to T*
    template<class U>
    TComPtr(_Inout_ TComPtr<U>&& other, typename Details::EnableIf<Details::IsConvertible<U*, T*>::value, void*>::type* = 0) throw() :
        ptr_(other.ptr_)
    {
        other.ptr_ = nullptr;
    }
#pragma endregion

#pragma region destructor
    ~TComPtr() throw()
    {
        InternalRelease();
    }
#pragma endregion

#pragma region assignment
    TComPtr& operator=(decltype(__nullptr)) throw()
    {
        InternalRelease();
        return *this;
    }

    TComPtr& operator=(_In_opt_ T* other) throw()
    {
        if (ptr_ != other)
        {
            TComPtr(other).Swap(*this);
        }
        return *this;
    }

    template <typename U>
    TComPtr& operator=(_In_opt_ U* other) throw()
    {
        TComPtr(other).Swap(*this);
        return *this;
    }

    TComPtr& operator=(const TComPtr& other) throw()
    {
        if (ptr_ != other.ptr_)
        {
            TComPtr(other).Swap(*this);
        }
        return *this;
    }

    template<class U>
    TComPtr& operator=(const TComPtr<U>& other) throw()
    {
        TComPtr(other).Swap(*this);
        return *this;
    }

    TComPtr& operator=(_Inout_ TComPtr&& other) throw()
    {
        TComPtr(static_cast<TComPtr&&>(other)).Swap(*this);
        return *this;
    }

    template<class U>
    TComPtr& operator=(_Inout_ TComPtr<U>&& other) throw()
    {
        TComPtr(static_cast<TComPtr<U>&&>(other)).Swap(*this);
        return *this;
    }
#pragma endregion

#pragma region modifiers
    void Swap(_Inout_ TComPtr&& r) throw()
    {
        T* tmp = ptr_;
        ptr_ = r.ptr_;
        r.ptr_ = tmp;
    }

    void Swap(_Inout_ TComPtr& r) throw()
    {
        T* tmp = ptr_;
        ptr_ = r.ptr_;
        r.ptr_ = tmp;
    }
#pragma endregion

    operator Details::BoolType() const throw()
    {
        return Get() != nullptr ? &Details::BoolStruct::Member : nullptr;
    }

    T* Get() const throw()
    {
        return ptr_;
    }

#if (defined(_DEBUG) || defined(DBG)) && defined(__REMOVE_IUNKNOWN_METHODS__)
    typename Details::RemoveIUnknown<InterfaceType>::ReturnType* operator->() const throw()
    {
        return static_cast<typename Details::RemoveIUnknown<InterfaceType>::ReturnType*>(ptr_);
    }
#else
    InterfaceType* operator->() const throw()
    {
        return ptr_;
    }
#endif

    Details::ComPtrRef<TComPtr<T>> operator&() throw()
    {
        return Details::ComPtrRef<TComPtr<T>>(this);
    }

    const Details::ComPtrRef<const TComPtr<T>> operator&() const throw()
    {
        return Details::ComPtrRef<const TComPtr<T>>(this);
    }

    T* const* GetAddressOf() const throw()
    {
        return &ptr_;
    }

    T** GetAddressOf() throw()
    {
        return &ptr_;
    }

    T** ReleaseAndGetAddressOf() throw()
    {
        InternalRelease();
        return &ptr_;
    }

    T* Detach() throw()
    {
        T* ptr = ptr_;
        ptr_ = nullptr;
        return ptr;
    }

    void Attach(_In_opt_ InterfaceType* other) throw()
    {
        if (ptr_ != nullptr)
        {
            auto ref = ptr_->Release();
            (void)ref;
            // Attaching to the same object only works if duplicate references are being coalesced. Otherwise
            // re-attaching will cause the pointer to be released and may cause a crash on a subsequent dereference.
            __WRL_ASSERT__(ref != 0 || ptr_ != other);
        }

        ptr_ = other;
    }

    unsigned long Reset()
    {
        return InternalRelease();
    }

    // Previously, unsafe behavior could be triggered when 'this' is TComPtr<IInspectable> or TComPtr<IUnknown> and CopyTo is used to copy to another type U.
    // The user will use operator& to convert the destination into a ComPtrRef, which can then implicit cast to IInspectable** and IUnknown**.
    // If this overload of CopyTo is not present, it will implicitly cast to IInspectable or IUnknown and match CopyTo(InterfaceType**) instead.
    // A valid polymoprhic downcast requires run-time type checking via QueryInterface, so CopyTo(InterfaceType**) will break type safety.
    // This overload matches ComPtrRef before the implicit cast takes place, preventing the unsafe downcast.
    template <typename U>
    HRESULT CopyTo(Details::ComPtrRef<TComPtr<U>> ptr, typename Details::EnableIf<
        ((Details::IsSame<T, IInspectable>::value && !Details::IsSame<U, IUnknown>::value) || (Details::IsSame<T, IUnknown>::value))
        && !Details::IsSame<U*, T*>::value, void*>::type* = 0) const throw()
    {
        return ptr_->QueryInterface(__uuidof(U), ptr);
    }

    HRESULT CopyTo(_Outptr_result_maybenull_ InterfaceType** ptr) const throw()
    {
        InternalAddRef();
        *ptr = ptr_;
        return S_OK;
    }

    HRESULT CopyTo(REFIID riid, _Outptr_result_nullonfailure_ void** ptr) const throw()
    {
        return ptr_->QueryInterface(riid, ptr);
    }

    template<typename U>
    HRESULT CopyTo(_Outptr_result_nullonfailure_ U** ptr) const throw()
    {
        return ptr_->QueryInterface(__uuidof(U), reinterpret_cast<void**>(ptr));
    }

    // query for U interface
    template<typename U>
    HRESULT As(_Inout_ Details::ComPtrRef<TComPtr<U>> p) const throw()
    {
        return ptr_->QueryInterface(__uuidof(U), p);
    }

    // query for U interface
    template<typename U>
    HRESULT As(_Out_ TComPtr<U>* p) const throw()
    {
        return ptr_->QueryInterface(__uuidof(U), reinterpret_cast<void**>(p->ReleaseAndGetAddressOf()));
    }

    // query for riid interface and return as IUnknown
    HRESULT AsIID(REFIID riid, _Out_ TComPtr<IUnknown>* p) const throw()
    {
        return ptr_->QueryInterface(riid, reinterpret_cast<void**>(p->ReleaseAndGetAddressOf()));
    }

    HRESULT AsWeak(_Out_ WeakRef* pWeakRef) const throw()
    {
        return ::Microsoft::WRL::AsWeak(ptr_, pWeakRef);
    }

#pragma region Application Family or OneCore Family
#if WINAPI_FAMILY_PARTITION(WINAPI_PARTITION_APP | WINAPI_PARTITION_SYSTEM)

#if (NTDDI_VERSION >= NTDDI_WINBLUE)

    HRESULT AsAgile(_Out_ AgileRef* pAgile) const throw()
    {
        return ::Microsoft::WRL::AsAgile(ptr_, pAgile);
    }

#endif // (NTDDI_VERSION >= NTDDI_WINBLUE)

#endif /* WINAPI_FAMILY_PARTITION(WINAPI_PARTITION_APP | WINAPI_PARTITION_SYSTEM) */
#pragma endregion

};    // TComPtr